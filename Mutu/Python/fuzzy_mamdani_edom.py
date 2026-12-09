#!/usr/bin/env python3
"""Per-Category Mamdani Fuzzy Inference System for Mutu (EDOM).

Implements the specification from:
- instructions.md
- design_input_output_pbl_fuzzy_edom.md (4 Likert [1..5] category inputs -> 4 fuzzy category outputs [20..100])
- fuzzy_edom_rules.md (20 active Layer 1 per-category Mamdani rules #1-#20; 5 Layer 2 combination rules #21-#25 archived)

Layer 1 (Active): Each competency category (Pedagogik, Profesional, Kepribadian, Sosial) runs its own
5-rule Mamdani inference + Centroid defuzzification on [20..100], yielding EDOM score:

    z_base = (z_ped + z_pro + z_kep + z_sos) / 4

Layer 2 (Archived / disabled by default): 5 majority-based combination rules (#21-#25) over the 4 crisp
category terms remain defined in COMBINATION_RULES with enabled=False for archival and future reactivation.

Zero third-party dependencies (Python 3 standard library only) so the .NET WinForms
application can execute it reliably on any machine with Python 3 installed.

CLI usage:
    Single evaluation:
        python fuzzy_mamdani_edom.py --ped 4.5 --pro 4.2 --kep 4.8 --sos 4.0
        python fuzzy_mamdani_edom.py --ped 74.44 --pro 78.75 --kep 81.67 --sos 75.00 --scale 100 --trace

    Batch JSON mode (stdin -> stdout):
        python fuzzy_mamdani_edom.py --batch
        Input JSON:  [{"id": 1, "pedagogik": 4.5, "profesional": 4.2, "kepribadian": 4.8, "sosial": 4.0, "scale": 5}]
        Output JSON: [{"id": 1, "base_score": 83.21, "crisp_score": 83.21, "category_scores": {...}, ...}]
"""

from __future__ import annotations

import argparse
import json
import sys
from decimal import Decimal, ROUND_HALF_UP
from typing import Dict, Iterable, List, Optional, Tuple

CATEGORIES: Tuple[str, ...] = (
    "Pedagogik",
    "Profesional",
    "Kepribadian",
    "Sosial",
)

TERMS: Tuple[str, ...] = (
    "Sangat_Kurang",
    "Kurang",
    "Cukup",
    "Baik",
    "Sangat_Baik",
)

TERM_LABELS: Dict[str, str] = {
    "Sangat_Kurang": "Sangat Kurang",
    "Kurang": "Kurang",
    "Cukup": "Cukup",
    "Baik": "Baik",
    "Sangat_Baik": "Sangat Baik",
}

TERM_GRADES: Dict[str, str] = {
    "Sangat_Baik": "A",
    "Baik": "B",
    "Cukup": "C",
    "Kurang": "D",
    "Sangat_Kurang": "E",
}

TERM_RANK: Dict[str, int] = {term: idx for idx, term in enumerate(TERMS)}

# Input membership functions on Likert scale [1.0, 5.0]
INPUT_MF_PARAMS: Dict[str, Tuple[float, float, float]] = {
    "Sangat_Kurang": (1.0, 1.0, 2.0),  # Segitiga Kanan
    "Kurang": (1.0, 2.0, 3.0),         # Segitiga
    "Cukup": (2.0, 3.0, 4.0),          # Segitiga
    "Baik": (3.0, 4.0, 5.0),           # Segitiga
    "Sangat_Baik": (4.0, 5.0, 5.0),    # Segitiga Kiri
}

# Output membership functions on EDOM scale [20.0, 100.0] (shared by all 4 category outputs)
OUTPUT_MF_PARAMS: Dict[str, Tuple[float, float, float]] = {
    "Sangat_Kurang": (20.0, 20.0, 40.0),   # Segitiga Kanan
    "Kurang": (20.0, 40.0, 60.0),          # Segitiga
    "Cukup": (40.0, 60.0, 80.0),           # Segitiga
    "Baik": (60.0, 80.0, 100.0),           # Segitiga
    "Sangat_Baik": (80.0, 100.0, 100.0),   # Segitiga Kiri
}

OUTPUT_DOMAIN_MIN: float = 20.0
OUTPUT_DOMAIN_MAX: float = 100.0
DEFAULT_INTEGRATION_STEP: float = 0.05

RuleKey = Tuple[str, str]  # (Category, InputTerm)

# 20 per-category Mamdani rules (4 categories x 5 fuzzy sets)
RULES: Dict[RuleKey, Tuple[int, str]] = {
    # A. Pedagogik (#1 - #5)
    ("Pedagogik", "Sangat_Kurang"):   (1, "Sangat_Kurang"),
    ("Pedagogik", "Kurang"):          (2, "Kurang"),
    ("Pedagogik", "Cukup"):           (3, "Cukup"),
    ("Pedagogik", "Baik"):            (4, "Baik"),
    ("Pedagogik", "Sangat_Baik"):     (5, "Sangat_Baik"),
    # B. Profesional (#6 - #10)
    ("Profesional", "Sangat_Kurang"): (6, "Sangat_Kurang"),
    ("Profesional", "Kurang"):        (7, "Kurang"),
    ("Profesional", "Cukup"):         (8, "Cukup"),
    ("Profesional", "Baik"):          (9, "Baik"),
    ("Profesional", "Sangat_Baik"):   (10, "Sangat_Baik"),
    # C. Kepribadian (#11 - #15)
    ("Kepribadian", "Sangat_Kurang"): (11, "Sangat_Kurang"),
    ("Kepribadian", "Kurang"):        (12, "Kurang"),
    ("Kepribadian", "Cukup"):         (13, "Cukup"),
    ("Kepribadian", "Baik"):          (14, "Baik"),
    ("Kepribadian", "Sangat_Baik"):   (15, "Sangat_Baik"),
    # D. Sosial (#16 - #20)
    ("Sosial", "Sangat_Kurang"):      (16, "Sangat_Kurang"),
    ("Sosial", "Kurang"):             (17, "Kurang"),
    ("Sosial", "Cukup"):              (18, "Cukup"),
    ("Sosial", "Baik"):               (19, "Baik"),
    ("Sosial", "Sangat_Baik"):        (20, "Sangat_Baik"),
}


def trimf(x: float, a: float, b: float, c: float) -> float:
    """Triangular membership function supporting left/right shoulder edges."""
    if a == b:  # Segitiga Kanan (shoulder at left boundary)
        if x <= a:
            return 1.0
        if x >= c:
            return 0.0
        return (c - x) / (c - b)

    if b == c:  # Segitiga Kiri (shoulder at right boundary)
        if x >= c:
            return 1.0
        if x <= a:
            return 0.0
        return (x - a) / (b - a)

    if x <= a or x >= c:
        return 0.0
    if x <= b:
        return (x - a) / (b - a)
    return (c - x) / (c - b)


def clamp(value: float, low: float, high: float) -> float:
    return max(low, min(high, value))


def round_half_up(value: float, digits: int = 2) -> float:
    quant = Decimal("1." + ("0" * digits)) if digits > 0 else Decimal("1")
    return float(Decimal(str(value)).quantize(quant, rounding=ROUND_HALF_UP))


def normalize_input_to_likert(raw_value: float, scale: int = 5) -> float:
    """Converts input value from Likert (1..5) or Index (0..100) into clamped [1.0, 5.0]."""
    likert = (raw_value / 20.0) if scale == 100 else raw_value
    return clamp(float(likert), 1.0, 5.0)


def fuzzify_input(likert_value: float) -> Dict[str, float]:
    """Computes membership degrees for all 5 linguistic terms on Likert [1..5]."""
    x = clamp(float(likert_value), 1.0, 5.0)
    return {
        term: trimf(x, a, b, c)
        for term, (a, b, c) in INPUT_MF_PARAMS.items()
    }


# Grade cut-offs on the crisp score (z*).
# Derived from the INPUT crossover points: the score the centroid produces when a
# category's Likert mean sits exactly where two neighbouring input sets cross at 0.5
# (mean = 1.5, 2.5, 3.5, 4.5). Because the output sets are half triangles at the edges,
# the centroid range is 26.67..93.33, so the crossovers fall at these scores, not 30/50/70/90.
GRADE_CUTOFF_LIKERT: Tuple[float, ...] = (1.5, 2.5, 3.5, 4.5)
GRADE_CUTOFFS: Tuple[Tuple[float, str], ...] = (
    (82.38, "Sangat_Baik"),   # A  : z* >= 82.38
    (70.00, "Baik"),          # B  : 70.00 <= z* < 82.38
    (50.00, "Cukup"),         # C  : 50.00 <= z* < 70.00
    (37.62, "Kurang"),        # D  : 37.62 <= z* < 50.00
)


# Layer 2 combination rules (#21 - #25): ARCHIVED / disabled by default (`enabled: False`).
# Kept intact for archival and can be re-activated individually by setting `enabled: True`.
COMBINATION_RULES: Tuple[Dict[str, object], ...] = (
    {
        "rule_number": 21,
        "level": "Sangat_Baik",
        "direction": "floor",
        "term": "Sangat_Baik",
        "min_count": 3,
        "description": "Minimal 3 kategori Sangat Baik -> EDOM minimal Sangat Baik (floor)",
        "enabled": False,
    },
    {
        "rule_number": 22,
        "level": "Baik",
        "direction": "floor",
        "term": "Baik",
        "min_count": 3,
        "description": "Minimal 3 kategori Baik atau lebih -> EDOM minimal Baik (floor)",
        "enabled": False,
    },
    {
        "rule_number": 23,
        "level": "Cukup",
        "direction": "floor",
        "term": "Cukup",
        "min_count": 3,
        "description": "Minimal 3 kategori Cukup atau lebih -> EDOM minimal Cukup (floor)",
        "enabled": False,
    },
    {
        "rule_number": 24,
        "level": "Kurang",
        "direction": "cap",
        "term": "Kurang",
        "min_count": 3,
        "description": "Minimal 3 kategori Kurang atau lebih rendah -> EDOM maksimal Kurang (cap)",
        "enabled": False,
    },
    {
        "rule_number": 25,
        "level": "Sangat_Kurang",
        "direction": "cap",
        "term": "Sangat_Kurang",
        "min_count": 3,
        "description": "Minimal 3 kategori Sangat Kurang -> EDOM maksimal Sangat Kurang (cap)",
        "enabled": False,
    },
)


def resolve_dominant_output_term(crisp_score: float) -> str:
    """Maps a crisp score to its linguistic term / grade using GRADE_CUTOFFS (half-open intervals)."""
    for lower_bound, term in GRADE_CUTOFFS:
        if crisp_score >= lower_bound:
            return term
    return "Sangat_Kurang"


def get_term_lower_bound(term: str) -> float:
    """Derives the inclusive lower bound of a linguistic term directly from GRADE_CUTOFFS."""
    for lower_bound, cutoff_term in GRADE_CUTOFFS:
        if cutoff_term == term:
            return lower_bound
    return OUTPUT_DOMAIN_MIN


def get_term_upper_bound(term: str) -> float:
    """Derives the inclusive upper bound of a linguistic term from GRADE_CUTOFFS (next cut-off minus 0.01)."""
    rank = TERM_RANK[term]
    if rank >= len(TERMS) - 1:
        return OUTPUT_DOMAIN_MAX
    next_term = TERMS[rank + 1]
    next_lower = get_term_lower_bound(next_term)
    return round_half_up(next_lower - 0.01, 2)


class MamdaniEdomEngine:
    """Mamdani Fuzzy Inference Engine (20 active Layer 1 per-category rules + 5 archived Layer 2 combination rules)."""

    def __init__(
        self,
        integration_step: float = DEFAULT_INTEGRATION_STEP,
        combination_rules: Optional[Iterable[Dict[str, object]]] = None,
    ) -> None:
        self.rules: Dict[RuleKey, Tuple[int, str]] = dict(RULES)
        source_combo = COMBINATION_RULES if combination_rules is None else combination_rules
        self.combination_rules: List[Dict[str, object]] = [dict(r) for r in source_combo]
        self.step: float = float(integration_step)

        # Precompute output domain grid and output membership curves once for fast batch runs
        steps = int(round((OUTPUT_DOMAIN_MAX - OUTPUT_DOMAIN_MIN) / self.step))
        self._z_grid: List[float] = [
            OUTPUT_DOMAIN_MIN + (i * self.step) for i in range(steps + 1)
        ]
        self._z_grid[-1] = OUTPUT_DOMAIN_MAX

        self._output_curves: Dict[str, List[float]] = {
            term: [trimf(z, a, b, c) for z in self._z_grid]
            for term, (a, b, c) in OUTPUT_MF_PARAMS.items()
        }

    def evaluate_category(
        self,
        category: str,
        likert_value: float,
        include_trace: bool = False,
    ) -> Dict[str, object]:
        """Runs 5-rule Mamdani inference + Centroid defuzzification for a single category."""
        mu_in = fuzzify_input(likert_value)
        output_agg: Dict[str, float] = {term: 0.0 for term in TERMS}
        fired_rules: List[Dict[str, object]] = []

        for in_term in TERMS:
            alpha = mu_in[in_term]
            if alpha <= 0.0:
                continue
            rule_no, out_term = self.rules[(category, in_term)]
            if alpha > output_agg[out_term]:
                output_agg[out_term] = alpha

            if include_trace:
                cat_key = category.lower()
                fired_rules.append({
                    "rule_number": rule_no,
                    "category": category,
                    "input_term": TERM_LABELS[in_term],
                    "pedagogik": TERM_LABELS[in_term] if cat_key == "pedagogik" else "-",
                    "profesional": TERM_LABELS[in_term] if cat_key == "profesional" else "-",
                    "kepribadian": TERM_LABELS[in_term] if cat_key == "kepribadian" else "-",
                    "sosial": TERM_LABELS[in_term] if cat_key == "sosial" else "-",
                    "output": f"{category}: {TERM_LABELS[out_term]}",
                    "output_term": TERM_LABELS[out_term],
                    "alpha": round_half_up(alpha, 4),
                })

        # Defuzzification (Centroid / Center of Area via trapezoidal integration)
        active_outputs = [
            (alpha, self._output_curves[term])
            for term, alpha in output_agg.items()
            if alpha > 0.0
        ]

        z_grid = self._z_grid
        n = len(z_grid)
        mu_agg = [0.0] * n
        numerator = 0.0
        denominator = 0.0

        if not active_outputs:
            crisp_raw = OUTPUT_DOMAIN_MIN
        else:
            for alpha, curve in active_outputs:
                for i in range(n):
                    clipped = alpha if alpha < curve[i] else curve[i]
                    if clipped > mu_agg[i]:
                        mu_agg[i] = clipped

            for i in range(n - 1):
                z0 = z_grid[i]
                z1 = z_grid[i + 1]
                y0 = mu_agg[i]
                y1 = mu_agg[i + 1]
                dz = z1 - z0
                denominator += 0.5 * (y0 + y1) * dz
                numerator += 0.5 * ((z0 * y0) + (z1 * y1)) * dz

            crisp_raw = (numerator / denominator) if denominator > 0.0 else OUTPUT_DOMAIN_MIN

        crisp_score = round_half_up(crisp_raw, 2)
        dominant_term = resolve_dominant_output_term(crisp_score)

        return {
            "category": category,
            "likert": round_half_up(likert_value, 4),
            "crisp_raw": crisp_raw,
            "crisp_score": crisp_score,
            "fuzzy_term": dominant_term,
            "predikat": TERM_LABELS[dominant_term],
            "huruf_mutu": TERM_GRADES[dominant_term],
            "input_memberships": mu_in,
            "output_aggregation": output_agg,
            "fired_rules": fired_rules,
            "active_rules_count": sum(1 for v in mu_in.values() if v > 0.0),
            "numerator": numerator,
            "denominator": denominator,
            "mu_agg": mu_agg,
        }

    def evaluate(
        self,
        pedagogik: float,
        profesional: float,
        kepribadian: float,
        sosial: float,
        scale: int = 5,
        include_trace: bool = False,
    ) -> Dict[str, object]:
        inputs_by_cat: Dict[str, float] = {
            "Pedagogik": normalize_input_to_likert(pedagogik, scale),
            "Profesional": normalize_input_to_likert(profesional, scale),
            "Kepribadian": normalize_input_to_likert(kepribadian, scale),
            "Sosial": normalize_input_to_likert(sosial, scale),
        }

        cat_results: Dict[str, Dict[str, object]] = {
            cat: self.evaluate_category(cat, inputs_by_cat[cat], include_trace=include_trace)
            for cat in CATEGORIES
        }

        # Layer 1 base EDOM = average of the 4 unrounded category centroids, rounded half-up to 2 decimals
        cat_sum_raw = sum(float(cat_results[cat]["crisp_raw"]) for cat in CATEGORIES)
        base_score = round_half_up(cat_sum_raw / float(len(CATEGORIES)), 2)

        # Layer 2 (archived by default): derive crisp category terms and evaluate any enabled combination rules
        layer2_active = any(bool(r.get("enabled", True)) for r in self.combination_rules)
        category_terms: Dict[str, str] = {
            cat.lower(): resolve_dominant_output_term(float(cat_results[cat]["crisp_score"]))
            for cat in CATEGORIES
        }
        crisp_score, combination_rules_fired = self._apply_combination_rules(base_score, category_terms)
        dominant_term = resolve_dominant_output_term(crisp_score)
        active_rules_count = sum(int(cat_results[cat]["active_rules_count"]) for cat in CATEGORIES)

        # Combined output aggregation (average alpha per term across the 4 categories for overview display)
        combined_output_agg: Dict[str, float] = {
            term: round_half_up(
                sum(float(cat_results[cat]["output_aggregation"][term]) for cat in CATEGORIES) / 4.0,
                4,
            )
            for term in TERMS
        }

        payload: Dict[str, object] = {
            "base_score": base_score,
            "crisp_score": crisp_score,
            "fuzzy_term": dominant_term,
            "predikat": TERM_LABELS[dominant_term],
            "huruf_mutu": TERM_GRADES[dominant_term],
            "active_rules_count": active_rules_count,
            "input_likert": {
                cat.lower(): cat_results[cat]["likert"] for cat in CATEGORIES
            },
            "category_scores": {
                cat.lower(): cat_results[cat]["crisp_score"] for cat in CATEGORIES
            },
            "category_terms": category_terms,
            "combination_rules_fired": combination_rules_fired,
            "output_aggregation": combined_output_agg,
        }

        if include_trace:
            all_fired: List[Dict[str, object]] = []
            for cat in CATEGORIES:
                all_fired.extend(cat_results[cat]["fired_rules"])
            all_fired.sort(key=lambda r: (int(r["rule_number"]), -float(r["alpha"])))

            # Combine normalized per-category output curves (equal area weight per category)
            # so the plotted combined curve reflects the average of the 4 category centroids
            z_grid = self._z_grid
            n = len(z_grid)
            combined_mu = [0.0] * n
            for i in range(n):
                combined_mu[i] = sum(float(cat_results[cat]["mu_agg"][i]) for cat in CATEGORIES) / 4.0

            stride = max(1, int(round(0.5 / self.step)))
            curve_points = [
                [round_half_up(z_grid[i], 2), round_half_up(combined_mu[i], 4)]
                for i in range(0, n, stride)
            ]
            if curve_points[-1][0] != OUTPUT_DOMAIN_MAX:
                curve_points.append([OUTPUT_DOMAIN_MAX, round_half_up(combined_mu[-1], 4)])

            payload["input_memberships"] = {
                cat.lower(): {
                    t: round_half_up(v, 4)
                    for t, v in cat_results[cat]["input_memberships"].items()
                }
                for cat in CATEGORIES
            }
            payload["category_traces"] = {
                cat.lower(): {
                    "crisp_score": cat_results[cat]["crisp_score"],
                    "fuzzy_term": category_terms[cat.lower()],
                    "predikat": cat_results[cat]["predikat"],
                    "huruf_mutu": cat_results[cat]["huruf_mutu"],
                    "numerator": round_half_up(float(cat_results[cat]["numerator"]), 4),
                    "denominator": round_half_up(float(cat_results[cat]["denominator"]), 4),
                    "output_aggregation": {
                        t: round_half_up(v, 4)
                        for t, v in cat_results[cat]["output_aggregation"].items()
                    },
                }
                for cat in CATEGORIES
            }
            defuzz_method = (
                "Centroid Per Kategori + Rata-rata 4 Kategori + Aturan Kombinasi Layer 2"
                if layer2_active
                else "Centroid Per Kategori + Rata-rata 4 Kategori (20 Aturan Aktif)"
            )
            payload["active_rules"] = all_fired
            payload["defuzzification"] = {
                "method": defuzz_method,
                "base_score": base_score,
                "adjusted_by_layer2": crisp_score != base_score,
                "numerator": round_half_up(cat_sum_raw, 4),
                "denominator": float(len(CATEGORIES)),
                "curve_points": curve_points,
            }

        return payload

    def _apply_combination_rules(
        self,
        base_score: float,
        category_terms: Dict[str, str],
    ) -> Tuple[float, List[Dict[str, object]]]:
        """Evaluates Layer 2 combination rules (#21-#25) on crisp category terms."""
        ranks = [TERM_RANK[t] for t in category_terms.values()]
        fired_floors: List[Tuple[float, Dict[str, object]]] = []
        fired_caps: List[Tuple[float, Dict[str, object]]] = []
        fired_entries: List[Dict[str, object]] = []

        for rule in self.combination_rules:
            if not bool(rule.get("enabled", True)):
                continue

            direction = str(rule["direction"])
            target_term = str(rule["term"])
            target_rank = TERM_RANK[target_term]
            min_count = int(rule.get("min_count", 3))

            if direction == "floor":
                matched = sum(1 for r in ranks if r >= target_rank)
                if matched < min_count:
                    continue
                bound = get_term_lower_bound(target_term)
                effect = f"floor >= {bound:.2f} ({TERM_LABELS[target_term]})"
                entry = {
                    "rule_number": int(rule["rule_number"]),
                    "direction": direction,
                    "term": target_term,
                    "bound": bound,
                    "description": str(rule["description"]),
                    "effect": effect,
                }
                fired_floors.append((bound, entry))
                fired_entries.append(entry)
            elif direction == "cap":
                matched = sum(1 for r in ranks if r <= target_rank)
                if matched < min_count:
                    continue
                bound = get_term_upper_bound(target_term)
                effect = f"cap <= {bound:.2f} ({TERM_LABELS[target_term]})"
                entry = {
                    "rule_number": int(rule["rule_number"]),
                    "direction": direction,
                    "term": target_term,
                    "bound": bound,
                    "description": str(rule["description"]),
                    "effect": effect,
                }
                fired_caps.append((bound, entry))
                fired_entries.append(entry)

        # Floors and caps cannot fire together (each needs >=3 of 4 categories)
        assert not (fired_floors and fired_caps), "Floor and cap combination rules cannot fire simultaneously."

        final_score = base_score
        if fired_floors:
            highest_floor = max(bound for bound, _ in fired_floors)
            final_score = max(base_score, highest_floor)
        elif fired_caps:
            lowest_cap = min(bound for bound, _ in fired_caps)
            final_score = min(base_score, lowest_cap)

        final_score = round_half_up(final_score, 2)
        return final_score, fired_entries

    def evaluate_batch(self, items: Iterable[Dict[str, object]]) -> List[Dict[str, object]]:
        results: List[Dict[str, object]] = []
        for item in items:
            scale = int(item.get("scale", 5))
            evaluated = self.evaluate(
                pedagogik=float(item["pedagogik"]),
                profesional=float(item["profesional"]),
                kepribadian=float(item["kepribadian"]),
                sosial=float(item["sosial"]),
                scale=scale,
            )
            if "id" in item:
                evaluated["id"] = item["id"]
            results.append(evaluated)
        return results


def build_arg_parser() -> argparse.ArgumentParser:
    parser = argparse.ArgumentParser(
        description="Per-Category Mamdani Fuzzy Inference Engine untuk Evaluasi Dosen Oleh Mahasiswa (Mutu EDOM)."
    )
    parser.add_argument("--batch", action="store_true", help="Baca array JSON dari stdin dan tulis hasil JSON ke stdout")
    parser.add_argument("--ped", type=float, help="Nilai Kompetensi Pedagogik")
    parser.add_argument("--pro", type=float, help="Nilai Kompetensi Profesional")
    parser.add_argument("--kep", type=float, help="Nilai Kompetensi Kepribadian")
    parser.add_argument("--sos", type=float, help="Nilai Kompetensi Sosial")
    parser.add_argument("--scale", type=int, choices=(5, 100), default=5, help="Skala input: 5 (Likert 1-5) atau 100 (Indeks 20-100)")
    parser.add_argument("--trace", action="store_true", help="Sertakan derajat keanggotaan input, aturan aktif, rincian kategori, dan kurva agregasi")
    parser.add_argument("--self-test", action="store_true", help="Jalankan verifikasi internal 20 aturan aktif Layer 1 (dan 5 aturan arsip Layer 2) & seluruh titik uji referensi")
    return parser


def run_self_test(engine: MamdaniEdomEngine) -> int:
    layer2_active = sum(1 for r in engine.combination_rules if bool(r.get("enabled", True)))
    layer2_archived = len(engine.combination_rules) - layer2_active
    assert len(engine.rules) == 20, f"Expected 20 Layer 1 rules, got {len(engine.rules)}"
    assert len(engine.combination_rules) == 5, f"Expected 5 archived Layer 2 rules, got {len(engine.combination_rules)}"
    assert layer2_active == 0, f"Expected 0 active Layer 2 rules by default, got {layer2_active}"

    # 1. Single-category mean -> z* reference checks (instructions.md section 7)
    single_cat_expected = [
        (1.0, 26.67),
        (1.5, 37.62),
        (2.0, 40.00),
        (2.5, 50.00),
        (3.0, 60.00),
        (3.5, 70.00),
        (4.0, 80.00),
        (4.5, 82.38),
        (5.0, 93.33),
    ]
    for likert, expected_z in single_cat_expected:
        got = float(engine.evaluate_category("Pedagogik", likert)["crisp_score"])
        assert abs(got - expected_z) <= 0.02, f"Single-category mean {likert}: expected {expected_z}, got {got}"

    # Cut-offs must equal the engine's score at the input crossover means (1.5, 2.5, 3.5, 4.5)
    for likert, (cutoff, _term) in zip(reversed(GRADE_CUTOFF_LIKERT), GRADE_CUTOFFS):
        got = float(engine.evaluate_category("Pedagogik", likert)["crisp_score"])
        assert abs(got - cutoff) <= 0.02, f"Cut-off for mean {likert}: table {cutoff}, engine {got}"

    # 2. Full-run reference table: verify default 20-rule engine (Layer 2 archived) AND unarchived Layer 2 engine
    full_run_cases = [
        # (label, (ped, pro, kep, sos), scale, expected_base, expected_combo_rules, expected_final, expected_grade)
        ("5, 5, 5, 1", (5.0, 5.0, 5.0, 1.0), 5, 76.67, [21, 22, 23], 82.38, "A"),
        ("5, 5, 5, 2", (5.0, 5.0, 5.0, 2.0), 5, 80.00, [21, 22, 23], 82.38, "A"),
        ("4.6, 4.6, 4.6, 1", (4.6, 4.6, 4.6, 1.0), 5, 69.30, [21, 22, 23], 82.38, "A"),
        ("4.5, 4.5, 4.5, 1", (4.5, 4.5, 4.5, 1.0), 5, 68.45, [21, 22, 23], 82.38, "A"),
        ("4.4, 4.4, 4.4, 5", (4.4, 4.4, 4.4, 5.0), 5, 84.46, [22, 23], 84.46, "A"),
        ("4.0, 4.0, 4.0, 1", (4.0, 4.0, 4.0, 1.0), 5, 66.67, [22, 23], 70.00, "B"),
        ("3.0, 3.0, 3.0, 5", (3.0, 3.0, 3.0, 5.0), 5, 68.33, [23], 68.33, "C"),
        ("2.5, 2.5, 2.5, 1", (2.5, 2.5, 2.5, 1.0), 5, 44.17, [23], 50.00, "C"),
        ("5, 5, 2, 2", (5.0, 5.0, 2.0, 2.0), 5, 66.67, [], 66.67, "C"),
        ("2, 2, 2, 5", (2.0, 2.0, 2.0, 5.0), 5, 53.33, [24], 49.99, "D"),
        ("1.2, 1.2, 1.2, 5", (1.2, 1.2, 1.2, 5.0), 5, 48.16, [24, 25], 37.61, "E"),
        ("4.66, 4.63, 4.67, 4.67", (4.66, 4.63, 4.67, 4.67), 5, 84.31, [21, 22, 23], 84.31, "A"),
        ("3.5, 4.0, 3.8, 3.2", (3.5, 4.0, 3.8, 3.2), 5, 72.50, [22, 23], 72.50, "B"),
        ("1.8, 2.4, 2.0, 2.5", (1.8, 2.4, 2.0, 2.5), 5, 44.50, [24], 44.50, "D"),
        ("5, 5, 5, 5", (5.0, 5.0, 5.0, 5.0), 5, 93.33, [21, 22, 23], 93.33, "A"),
        ("1, 1, 1, 1", (1.0, 1.0, 1.0, 1.0), 5, 26.67, [24, 25], 26.67, "E"),
        ("Sample kelas scale 100 (74.44, 78.75, 81.67, 75.00)", (74.44, 78.75, 81.67, 75.00), 100, 76.56, [22, 23], 76.56, "B"),
    ]

    unarchived_engine = MamdaniEdomEngine(
        combination_rules=[{**r, "enabled": True} for r in COMBINATION_RULES]
    )

    report = []
    for label, vals, scale, exp_base, exp_rules, exp_final, exp_grade in full_run_cases:
        # Active default engine (20 rules; Layer 2 archived)
        res = engine.evaluate(*vals, scale=scale)
        got_base = float(res["base_score"])
        got_crisp = float(res["crisp_score"])
        assert abs(got_base - exp_base) <= 0.02, f"{label}: expected base {exp_base}, got {got_base}"
        assert res["combination_rules_fired"] == [], f"{label}: expected no Layer 2 rules when archived"
        assert abs(got_crisp - got_base) <= 0.001, f"{label}: expected crisp == base when Layer 2 archived"
        exp_base_grade = TERM_GRADES[resolve_dominant_output_term(got_base)]
        assert res["huruf_mutu"] == exp_base_grade, f"{label}: expected base grade '{exp_base_grade}', got '{res['huruf_mutu']}'"

        # Archived Layer 2 regression verification
        arch_res = unarchived_engine.evaluate(*vals, scale=scale)
        arch_final = float(arch_res["crisp_score"])
        arch_fired = arch_res["combination_rules_fired"]
        arch_rules = [int(r["rule_number"]) for r in arch_fired]
        assert arch_rules == exp_rules, f"{label} (archived L2): expected combo rules {exp_rules}, got {arch_rules}"
        assert abs(arch_final - exp_final) <= 0.02, f"{label} (archived L2): expected final {exp_final}, got {arch_final}"
        assert arch_res["huruf_mutu"] == exp_grade, f"{label} (archived L2): expected grade '{exp_grade}', got '{arch_res['huruf_mutu']}'"

        # Monotonicity invariant: floor never lowers base_score; cap never raises base_score
        directions = {r["direction"] for r in arch_fired}
        if "floor" in directions:
            assert arch_final >= got_base, f"{label}: floor lowered score ({got_base} -> {arch_final})"
        if "cap" in directions:
            assert arch_final <= got_base, f"{label}: cap raised score ({got_base} -> {arch_final})"

        report.append({
            "case": label,
            "base_score": got_base,
            "combination_rules": [],
            "crisp_score": got_crisp,
            "predikat": res["predikat"],
            "huruf_mutu": res["huruf_mutu"],
        })

    # 3. Verify per-rule enabled toggle: enabling only #21 leaves #22-#25 off
    only_rule_21 = [
        {**r, "enabled": (int(r["rule_number"]) == 21)}
        for r in COMBINATION_RULES
    ]
    engine_r21 = MamdaniEdomEngine(combination_rules=only_rule_21)
    r21_res = engine_r21.evaluate(5.0, 5.0, 5.0, 1.0, scale=5)
    assert [int(r["rule_number"]) for r in r21_res["combination_rules_fired"]] == [21]
    assert abs(float(r21_res["crisp_score"]) - 82.38) <= 0.01
    r24_off = engine_r21.evaluate(2.0, 2.0, 2.0, 5.0, scale=5)
    assert r24_off["combination_rules_fired"] == []
    assert abs(float(r24_off["crisp_score"]) - 53.33) <= 0.01

    print(
        json.dumps(
            {
                "status": "OK",
                "layer1_rules": len(engine.rules),
                "layer2_rules_active": layer2_active,
                "layer2_rules_archived": layer2_archived,
                "tests": report,
            },
            ensure_ascii=False,
            indent=2,
        )
    )
    return 0


def main(argv: Optional[List[str]] = None) -> int:
    parser = build_arg_parser()
    args = parser.parse_args(argv)

    engine = MamdaniEdomEngine()

    if args.self_test:
        return run_self_test(engine)

    if args.batch:
        raw_stdin = sys.stdin.read().strip()
        if not raw_stdin:
            print("[]")
            return 0
        payload = json.loads(raw_stdin)
        if not isinstance(payload, list):
            raise ValueError("Input --batch harus berupa JSON array.")
        output = engine.evaluate_batch(payload)
        print(json.dumps(output, ensure_ascii=False))
        return 0

    if None in (args.ped, args.pro, args.kep, args.sos):
        parser.error("Berikan --ped, --pro, --kep, dan --sos, atau gunakan --batch / --self-test.")

    result = engine.evaluate(
        pedagogik=args.ped,
        profesional=args.pro,
        kepribadian=args.kep,
        sosial=args.sos,
        scale=args.scale,
        include_trace=args.trace,
    )
    print(json.dumps(result, ensure_ascii=False, indent=2))
    return 0


if __name__ == "__main__":
    try:
        sys.exit(main())
    except Exception as exc:  # noqa: BLE001
        sys.stderr.write(f"ERROR: {exc}\n")
        sys.exit(1)