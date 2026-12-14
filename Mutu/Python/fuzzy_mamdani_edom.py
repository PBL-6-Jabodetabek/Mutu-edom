#!/usr/bin/env python3
"""Hierarchical Mamdani Fuzzy Inference System (75 Rules, 4 Inputs -> 1 Output) for Mutu (EDOM).

Architecture (Multi-Input Single-Output / MISO Hierarchical Mamdani):
    4 Inputs (Likert 1.0..5.0, 5 triangular fuzzy sets each):
        - Pedagogik, Profesional, Kepribadian, Sosial

    Stage 1A — FIS Kompetensi Akademik (Rules #1..#25, 5x5 = 25 rules):
        IF Pedagogik IS p AND Profesional IS r THEN Kompetensi_Akademik IS out
        (Pedagogik has slight tie-break priority; strong imbalance penalty)

    Stage 1B — FIS Kompetensi Karakter (Rules #26..#50, 5x5 = 25 rules):
        IF Kepribadian IS k AND Sosial IS s THEN Kompetensi_Karakter IS out
        (Kepribadian/ethics has tie-break priority & stricter penalty when SK)

    Stage 2 — FIS Kinerja EDOM Final (Rules #51..#75, 5x5 = 25 rules):
        IF Kompetensi_Akademik IS a AND Kompetensi_Karakter IS c THEN Kinerja_EDOM IS out
        (Direct fuzzy-to-fuzzy propagation via MIN/MAX, Academic priority + Character veto)

    Single Defuzzification (Centroid / Center of Area on [20.0, 100.0]):
        Produces ONE final crisp EDOM performance score z* in [26.67, 93.33],
        mapped to Kinerja_EDOM decision level (Perlu Pembinaan Khusus .. Sangat Berprestasi)
        and academic grade (E .. A).

Zero third-party dependencies (Python 3 standard library only) so the .NET WinForms
application can execute it reliably on any machine with Python 3 installed.

CLI usage:
    Single evaluation:
        python fuzzy_mamdani_edom.py --ped 4.5 --pro 4.2 --kep 4.8 --sos 4.0
        python fuzzy_mamdani_edom.py --ped 3.7220 --pro 3.9375 --kep 4.0835 --sos 3.7500 --scale 5 --trace

    Batch JSON mode (stdin -> stdout):
        python fuzzy_mamdani_edom.py --batch
        Input JSON:  [{"id": 1, "pedagogik": 4.5, "profesional": 4.2, "kepribadian": 4.8, "sosial": 4.0, "scale": 5}]
        Output JSON: [{"id": 1, "base_score": ..., "crisp_score": ..., "rekomendasi_mutu": ..., ...}]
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

# Distinct semantic decision labels for the single final output variable (Kinerja_EDOM)
OUTPUT_DECISION_LABELS: Dict[str, str] = {
    "Sangat_Kurang": "Perlu Pembinaan Khusus",
    "Kurang": "Perlu Evaluasi",
    "Cukup": "Memenuhi Standar",
    "Baik": "Berkinerja Baik",
    "Sangat_Baik": "Sangat Berprestasi",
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

# Single Final Output (Kinerja_EDOM) membership functions on [20.0, 100.0]
OUTPUT_MF_PARAMS: Dict[str, Tuple[float, float, float]] = {
    "Sangat_Kurang": (20.0, 20.0, 40.0),   # Perlu Pembinaan Khusus (E)
    "Kurang": (20.0, 40.0, 60.0),          # Perlu Evaluasi (D)
    "Cukup": (40.0, 60.0, 80.0),           # Memenuhi Standar (C)
    "Baik": (60.0, 80.0, 100.0),           # Berkinerja Baik (B)
    "Sangat_Baik": (80.0, 100.0, 100.0),   # Sangat Berprestasi (A)
}

OUTPUT_DOMAIN_MIN: float = 20.0
OUTPUT_DOMAIN_MAX: float = 100.0
DEFAULT_INTEGRATION_STEP: float = 0.05

# Calibrated half-open cut-offs on final Centroid score z* in [26.67, 93.33].
# Exact centroids produced at balanced input crossover points (1.5, 2.5, 3.5, 4.5).
GRADE_CUTOFF_LIKERT: Tuple[float, ...] = (1.5, 2.5, 3.5, 4.5)
GRADE_CUTOFFS: Tuple[Tuple[float, str], ...] = (
    (82.38, "Sangat_Baik"),   # A : z* >= 82.38 (Sangat Berprestasi)
    (70.00, "Baik"),          # B : 70.00 <= z* < 82.38 (Berkinerja Baik)
    (50.00, "Cukup"),         # C : 50.00 <= z* < 70.00 (Memenuhi Standar)
    (37.62, "Kurang"),        # D : 37.62 <= z* < 50.00 (Perlu Evaluasi)
)

# Short code helper for readable 5x5 rule matrices
_T: Dict[str, str] = {
    "SK": "Sangat_Kurang",
    "K": "Kurang",
    "C": "Cukup",
    "B": "Baik",
    "SB": "Sangat_Baik",
}

# Stage 1A Matrix: Pedagogik (rows) x Profesional (cols) -> Kompetensi_Akademik (#1..#25)
# Pedagogik holds tie-break priority; severe imbalance (one SK) caps outcome.
_STAGE1A_MATRIX: Tuple[Tuple[str, ...], ...] = (
    # Pro: SK    K     C     B     SB
    ("SK", "SK", "K",  "K",  "C"),   # Ped = SK
    ("SK", "K",  "K",  "C",  "C"),   # Ped = K
    ("K",  "C",  "C",  "C",  "B"),   # Ped = C
    ("K",  "C",  "C",  "B",  "SB"),  # Ped = B  (revisi Opsi A: #18 B->C, #20 B->SB)
    ("C",  "C",  "B",  "SB", "SB"),  # Ped = SB
)

# Stage 1B Matrix: Kepribadian (rows) x Sosial (cols) -> Kompetensi_Karakter (#26..#50)
# Kepribadian (integrity/ethics) holds tie-break priority; SK Kepribadian caps at Kurang.
_STAGE1B_MATRIX: Tuple[Tuple[str, ...], ...] = (
    # Sos: SK    K     C     B     SB
    ("SK", "SK", "K",  "K",  "K"),   # Kep = SK
    ("SK", "K",  "K",  "C",  "C"),   # Kep = K
    ("K",  "C",  "C",  "C",  "B"),   # Kep = C
    ("K",  "C",  "C",  "B",  "SB"),  # Kep = B  (revisi Opsi A: #43 B->C, #45 B->SB)
    ("C",  "C",  "B",  "SB", "SB"),  # Kep = SB
)

# Stage 2 Matrix: Kompetensi_Akademik (rows) x Kompetensi_Karakter (cols) -> Kinerja_EDOM (#51..#75)
# Academic competence carries primary weight; per-cell upper bounds cap Character SK at C and Academic SK at D.
_STAGE2_MATRIX: Tuple[Tuple[str, ...], ...] = (
    # Kar: SK    K     C     B     SB
    ("SK", "SK", "SK", "K",  "K"),   # Akad = SK
    ("SK", "K",  "K",  "C",  "C"),   # Akad = K
    ("K",  "C",  "C",  "C",  "B"),   # Akad = C
    ("K",  "C",  "B",  "B",  "SB"),  # Akad = B  (revisi #70 B->SB agar Karakter=SB membedakan skor di atas Baik)
    ("C",  "C",  "B",  "SB", "SB"),  # Akad = SB
)

RulePairKey = Tuple[str, str]


def _build_stage_rules(
    matrix: Tuple[Tuple[str, ...], ...],
    start_rule_number: int,
) -> Dict[RulePairKey, Tuple[int, str]]:
    rules: Dict[RulePairKey, Tuple[int, str]] = {}
    rule_no = start_rule_number
    for r_idx, row_term in enumerate(TERMS):
        for c_idx, col_term in enumerate(TERMS):
            out_code = matrix[r_idx][c_idx]
            rules[(row_term, col_term)] = (rule_no, _T[out_code])
            rule_no += 1
    return rules


STAGE1A_RULES: Dict[RulePairKey, Tuple[int, str]] = _build_stage_rules(_STAGE1A_MATRIX, 1)
STAGE1B_RULES: Dict[RulePairKey, Tuple[int, str]] = _build_stage_rules(_STAGE1B_MATRIX, 26)
STAGE2_RULES: Dict[RulePairKey, Tuple[int, str]] = _build_stage_rules(_STAGE2_MATRIX, 51)
TOTAL_RULES_COUNT: int = len(STAGE1A_RULES) + len(STAGE1B_RULES) + len(STAGE2_RULES)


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


def resolve_dominant_output_term(crisp_score: float) -> str:
    """Maps a crisp score to its linguistic term / grade using GRADE_CUTOFFS (half-open intervals)."""
    for lower_bound, term in GRADE_CUTOFFS:
        if crisp_score >= lower_bound:
            return term
    return "Sangat_Kurang"


class MamdaniEdomEngine:
    """Hierarchical Mamdani Fuzzy Inference Engine (75 rules: 25 + 25 + 25, 4 inputs -> 1 output)."""

    def __init__(self, integration_step: float = DEFAULT_INTEGRATION_STEP) -> None:
        self.stage1a_rules: Dict[RulePairKey, Tuple[int, str]] = dict(STAGE1A_RULES)
        self.stage1b_rules: Dict[RulePairKey, Tuple[int, str]] = dict(STAGE1B_RULES)
        self.stage2_rules: Dict[RulePairKey, Tuple[int, str]] = dict(STAGE2_RULES)
        self.step: float = float(integration_step)

        # Precompute output domain grid [20, 100] and output membership curves once for fast batch runs
        steps = int(round((OUTPUT_DOMAIN_MAX - OUTPUT_DOMAIN_MIN) / self.step))
        self._z_grid: List[float] = [
            OUTPUT_DOMAIN_MIN + (i * self.step) for i in range(steps + 1)
        ]
        self._z_grid[-1] = OUTPUT_DOMAIN_MAX

        self._output_curves: Dict[str, List[float]] = {
            term: [trimf(z, a, b, c) for z in self._z_grid]
            for term, (a, b, c) in OUTPUT_MF_PARAMS.items()
        }

    def _infer_two_input_stage(
        self,
        mu_left: Dict[str, float],
        mu_right: Dict[str, float],
        stage_rules: Dict[RulePairKey, Tuple[int, str]],
        stage_code: str,
        include_trace: bool = False,
    ) -> Tuple[Dict[str, float], List[Dict[str, object]], int]:
        """Runs a 25-rule Mamdani MIN/MAX inference stage for 2 fuzzy variables."""
        output_agg: Dict[str, float] = {term: 0.0 for term in TERMS}
        fired_rules: List[Dict[str, object]] = []
        active_count = 0

        for left_term in TERMS:
            a_left = mu_left[left_term]
            if a_left <= 0.0:
                continue
            for right_term in TERMS:
                a_right = mu_right[right_term]
                if a_right <= 0.0:
                    continue

                alpha = a_left if a_left < a_right else a_right
                if alpha <= 0.0:
                    continue

                active_count += 1
                rule_no, out_term = stage_rules[(left_term, right_term)]
                if alpha > output_agg[out_term]:
                    output_agg[out_term] = alpha

                if include_trace:
                    if stage_code == "1A":
                        fired_rules.append({
                            "stage": "1A",
                            "rule_number": rule_no,
                            "pedagogik": TERM_LABELS[left_term],
                            "profesional": TERM_LABELS[right_term],
                            "kepribadian": "-",
                            "sosial": "-",
                            "output": f"Akademik: {TERM_LABELS[out_term]}",
                            "output_term": out_term,
                            "alpha": round_half_up(alpha, 4),
                        })
                    elif stage_code == "1B":
                        fired_rules.append({
                            "stage": "1B",
                            "rule_number": rule_no,
                            "pedagogik": "-",
                            "profesional": "-",
                            "kepribadian": TERM_LABELS[left_term],
                            "sosial": TERM_LABELS[right_term],
                            "output": f"Karakter: {TERM_LABELS[out_term]}",
                            "output_term": out_term,
                            "alpha": round_half_up(alpha, 4),
                        })
                    else:  # Stage 2 (Final Output)
                        fired_rules.append({
                            "stage": "2",
                            "rule_number": rule_no,
                            "pedagogik": f"Akad: {TERM_LABELS[left_term]}",
                            "profesional": "-",
                            "kepribadian": f"Kar: {TERM_LABELS[right_term]}",
                            "sosial": "-",
                            "output": f"EDOM: {OUTPUT_DECISION_LABELS[out_term]} ({TERM_GRADES[out_term]})",
                            "output_term": out_term,
                            "alpha": round_half_up(alpha, 4),
                        })

        return output_agg, fired_rules, active_count

    def _defuzzify_centroid(
        self,
        output_agg: Dict[str, float],
    ) -> Tuple[float, float, float, List[float]]:
        """Computes Mamdani Centroid (Center of Area) via trapezoidal numerical integration on [20, 100]."""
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
            return OUTPUT_DOMAIN_MIN, numerator, denominator, mu_agg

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
        return crisp_raw, numerator, denominator, mu_agg

    def evaluate(
        self,
        pedagogik: float,
        profesional: float,
        kepribadian: float,
        sosial: float,
        scale: int = 5,
        include_trace: bool = False,
    ) -> Dict[str, object]:
        # Stage 0: Normalize 4 inputs to Likert [1.0, 5.0] and fuzzify
        likert_ped = normalize_input_to_likert(pedagogik, scale)
        likert_pro = normalize_input_to_likert(profesional, scale)
        likert_kep = normalize_input_to_likert(kepribadian, scale)
        likert_sos = normalize_input_to_likert(sosial, scale)

        mu_ped = fuzzify_input(likert_ped)
        mu_pro = fuzzify_input(likert_pro)
        mu_kep = fuzzify_input(likert_kep)
        mu_sos = fuzzify_input(likert_sos)

        # Stage 1A: Pedagogik x Profesional -> Kompetensi_Akademik (#1..#25)
        mu_akademik, fired_1a, count_1a = self._infer_two_input_stage(
            mu_ped, mu_pro, self.stage1a_rules, "1A", include_trace=include_trace
        )

        # Stage 1B: Kepribadian x Sosial -> Kompetensi_Karakter (#26..#50)
        mu_karakter, fired_1b, count_1b = self._infer_two_input_stage(
            mu_kep, mu_sos, self.stage1b_rules, "1B", include_trace=include_trace
        )

        # Stage 2: Kompetensi_Akademik x Kompetensi_Karakter -> Kinerja_EDOM (#51..#75)
        mu_final, fired_2, count_2 = self._infer_two_input_stage(
            mu_akademik, mu_karakter, self.stage2_rules, "2", include_trace=include_trace
        )

        # Single Centroid Defuzzification for the ONE final output (Kinerja_EDOM)
        crisp_raw, numerator, denominator, mu_agg_curve = self._defuzzify_centroid(mu_final)
        crisp_score = round_half_up(crisp_raw, 2)
        dominant_term = resolve_dominant_output_term(crisp_score)
        active_rules_count = count_1a + count_1b + count_2

        # Informational intermediate crisp scores (not fed back into Stage 2; Stage 2 uses direct fuzzy propagation)
        acad_raw, _, _, _ = self._defuzzify_centroid(mu_akademik)
        char_raw, _, _, _ = self._defuzzify_centroid(mu_karakter)
        acad_score = round_half_up(acad_raw, 2)
        char_score = round_half_up(char_raw, 2)

        # Informational per-pillar normalized scores (Likert * 20) for UI pillar breakdown cards
        category_scores: Dict[str, float] = {
            "pedagogik": round_half_up(likert_ped * 20.0, 2),
            "profesional": round_half_up(likert_pro * 20.0, 2),
            "kepribadian": round_half_up(likert_kep * 20.0, 2),
            "sosial": round_half_up(likert_sos * 20.0, 2),
        }
        category_terms: Dict[str, str] = {
            "pedagogik": max(mu_ped.items(), key=lambda kv: kv[1])[0],
            "profesional": max(mu_pro.items(), key=lambda kv: kv[1])[0],
            "kepribadian": max(mu_kep.items(), key=lambda kv: kv[1])[0],
            "sosial": max(mu_sos.items(), key=lambda kv: kv[1])[0],
        }

        payload: Dict[str, object] = {
            "base_score": crisp_score,
            "crisp_score": crisp_score,
            "fuzzy_term": dominant_term,
            "predikat": TERM_LABELS[dominant_term],
            "rekomendasi_mutu": OUTPUT_DECISION_LABELS[dominant_term],
            "huruf_mutu": TERM_GRADES[dominant_term],
            "active_rules_count": active_rules_count,
            "total_rules_count": TOTAL_RULES_COUNT,
            "input_likert": {
                "pedagogik": round_half_up(likert_ped, 4),
                "profesional": round_half_up(likert_pro, 4),
                "kepribadian": round_half_up(likert_kep, 4),
                "sosial": round_half_up(likert_sos, 4),
            },
            "stage1_scores": {
                "kompetensi_akademik": acad_score,
                "kompetensi_karakter": char_score,
            },
            "category_scores": category_scores,
            "category_terms": category_terms,
            "combination_rules_fired": [],
            "output_aggregation": {
                term: round_half_up(mu_final[term], 4) for term in TERMS
            },
        }

        if include_trace:
            all_fired = fired_1a + fired_1b + fired_2
            all_fired.sort(key=lambda r: int(r["rule_number"]))

            z_grid = self._z_grid
            n = len(z_grid)
            stride = max(1, int(round(0.5 / self.step)))
            curve_points = [
                [round_half_up(z_grid[i], 2), round_half_up(mu_agg_curve[i], 4)]
                for i in range(0, n, stride)
            ]
            if curve_points[-1][0] != OUTPUT_DOMAIN_MAX:
                curve_points.append([OUTPUT_DOMAIN_MAX, round_half_up(mu_agg_curve[-1], 4)])

            payload["input_memberships"] = {
                "pedagogik": {t: round_half_up(v, 4) for t, v in mu_ped.items()},
                "profesional": {t: round_half_up(v, 4) for t, v in mu_pro.items()},
                "kepribadian": {t: round_half_up(v, 4) for t, v in mu_kep.items()},
                "sosial": {t: round_half_up(v, 4) for t, v in mu_sos.items()},
            }
            payload["stage1_memberships"] = {
                "kompetensi_akademik": {t: round_half_up(v, 4) for t, v in mu_akademik.items()},
                "kompetensi_karakter": {t: round_half_up(v, 4) for t, v in mu_karakter.items()},
            }
            payload["active_rules"] = all_fired
            payload["defuzzification"] = {
                "method": "Hierarchical Mamdani FIS (75 Aturan: 25+25+25) -> Centroid Tunggal [20..100]",
                "base_score": crisp_score,
                "adjusted_by_layer2": False,
                "numerator": round_half_up(numerator, 4),
                "denominator": round_half_up(denominator, 4),
                "curve_points": curve_points,
            }

        return payload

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
        description="Hierarchical Mamdani Fuzzy Inference Engine (75 Rules, 4 Inputs -> 1 Output) untuk Mutu EDOM."
    )
    parser.add_argument("--batch", action="store_true", help="Baca array JSON dari stdin dan tulis hasil JSON ke stdout")
    parser.add_argument("--ped", type=float, help="Nilai Kompetensi Pedagogik")
    parser.add_argument("--pro", type=float, help="Nilai Kompetensi Profesional")
    parser.add_argument("--kep", type=float, help="Nilai Kompetensi Kepribadian")
    parser.add_argument("--sos", type=float, help="Nilai Kompetensi Sosial")
    parser.add_argument("--scale", type=int, choices=(5, 100), default=5, help="Skala input: 5 (Likert 1-5) atau 100 (Indeks 20-100)")
    parser.add_argument("--trace", action="store_true", help="Sertakan derajat keanggotaan input, aturan aktif (75-rule HFS), dan kurva agregasi output tunggal")
    parser.add_argument("--self-test", action="store_true", help="Jalankan verifikasi internal 75 aturan Hierarchical Mamdani & skenario uji")
    return parser


def _assert_matrix_monotonic(name: str, matrix: Tuple[Tuple[str, ...], ...]) -> None:
    assert len(matrix) == 5 and all(len(row) == 5 for row in matrix), f"{name}: must be 5x5"
    ranks = [[TERM_RANK[_T[cell]] for cell in row] for row in matrix]
    for r in range(5):
        for c in range(4):
            assert ranks[r][c] <= ranks[r][c + 1], f"{name}: row {r} not monotonic at col {c}"
    for c in range(5):
        for r in range(4):
            assert ranks[r][c] <= ranks[r + 1][c], f"{name}: col {c} not monotonic at row {r}"
    for i in range(5):
        assert ranks[i][i] == i, f"{name}: diagonal ({i},{i}) must equal {i}"


def run_sensitivity_analysis(
    engine: MamdaniEdomEngine,
    grid_values: Tuple[float, ...] = (1.0, 1.7, 2.5, 3.3, 4.2, 5.0),
    delta: float = 0.5,
    threshold: float = 0.5,
) -> Dict[str, Dict[str, float]]:
    """Measures % of 6^4=1296 grid points where +-delta on each input shifts crisp_score by >= threshold."""
    points = [
        (p, r, k, s)
        for p in grid_values
        for r in grid_values
        for k in grid_values
        for s in grid_values
    ]
    total = len(points)
    base_scores = [
        float(engine.evaluate(p, r, k, s, scale=5)["crisp_score"])
        for (p, r, k, s) in points
    ]

    results: Dict[str, Dict[str, float]] = {}
    for idx, name in enumerate(CATEGORIES):
        changed_up = 0
        changed_down = 0
        for pt, base_z in zip(points, base_scores):
            up_pt = list(pt)
            up_pt[idx] = clamp(pt[idx] + delta, 1.0, 5.0)
            z_up = float(engine.evaluate(*up_pt, scale=5)["crisp_score"])
            if abs(z_up - base_z) >= threshold:
                changed_up += 1

            dn_pt = list(pt)
            dn_pt[idx] = clamp(pt[idx] - delta, 1.0, 5.0)
            z_dn = float(engine.evaluate(*dn_pt, scale=5)["crisp_score"])
            if abs(z_dn - base_z) >= threshold:
                changed_down += 1

        results[name] = {
            "pct_changed_up": round_half_up((changed_up / total) * 100.0, 2),
            "pct_changed_down": round_half_up((changed_down / total) * 100.0, 2),
        }
    return results


def run_self_test(engine: MamdaniEdomEngine) -> int:
    # 1. Structural completeness & monotonicity of all 3 matrices (25 + 25 + 25 = 75 rules)
    assert len(engine.stage1a_rules) == 25, f"Expected 25 Stage 1A rules, got {len(engine.stage1a_rules)}"
    assert len(engine.stage1b_rules) == 25, f"Expected 25 Stage 1B rules, got {len(engine.stage1b_rules)}"
    assert len(engine.stage2_rules) == 25, f"Expected 25 Stage 2 rules, got {len(engine.stage2_rules)}"
    assert TOTAL_RULES_COUNT == 75
    _assert_matrix_monotonic("Stage1A_Akademik", _STAGE1A_MATRIX)
    _assert_matrix_monotonic("Stage1B_Karakter", _STAGE1B_MATRIX)
    _assert_matrix_monotonic("Stage2_KinerjaEDOM", _STAGE2_MATRIX)

    # 2. Balanced diagonal reference checks (all 4 inputs equal -> exact calibrated centroids)
    balanced_expected = [
        (1.0, 26.67, "E"),
        (1.5, 37.62, "D"),
        (2.0, 40.00, "D"),
        (2.5, 50.00, "C"),
        (3.0, 60.00, "C"),
        (3.5, 70.00, "B"),
        (4.0, 80.00, "B"),
        (4.5, 82.38, "A"),
        (5.0, 93.33, "A"),
    ]
    for likert, expected_z, expected_grade in balanced_expected:
        res = engine.evaluate(likert, likert, likert, likert, scale=5)
        got = float(res["crisp_score"])
        assert abs(got - expected_z) <= 0.02, f"Balanced {likert}: expected {expected_z}, got {got}"
        assert res["huruf_mutu"] == expected_grade, f"Balanced {likert}: expected grade {expected_grade}, got {res['huruf_mutu']}"

    # 3. Non-linear MISO behavior checks (proving output != simple average / peer-to-peer)
    # 3a. Academic priority: (Ped=5, Pro=5, Kep=1, Sos=1) -> C (60.00), whereas (Ped=1, Pro=1, Kep=5, Sos=5) -> D (40.00)
    high_acad_low_char = engine.evaluate(5.0, 5.0, 1.0, 1.0, scale=5)
    low_acad_high_char = engine.evaluate(1.0, 1.0, 5.0, 5.0, scale=5)
    assert abs(float(high_acad_low_char["crisp_score"]) - 60.00) <= 0.02
    assert high_acad_low_char["huruf_mutu"] == "C"
    assert abs(float(low_acad_high_char["crisp_score"]) - 40.00) <= 0.02
    assert low_acad_high_char["huruf_mutu"] == "D"
    assert float(high_acad_low_char["crisp_score"]) > float(low_acad_high_char["crisp_score"])

    # 3b. Academic > Character tie-break: (4,4,3,3) -> B (80.00) > (3,3,4,4) -> C (60.00)
    acad_b_char_c = engine.evaluate(4.0, 4.0, 3.0, 3.0, scale=5)
    acad_c_char_b = engine.evaluate(3.0, 3.0, 4.0, 4.0, scale=5)
    assert abs(float(acad_b_char_c["crisp_score"]) - 80.00) <= 0.02
    assert abs(float(acad_c_char_b["crisp_score"]) - 60.00) <= 0.02

    # 3c. Zero dead-zone sweep across grid of mixed inputs
    sample_vals = (1.0, 1.7, 2.5, 3.3, 4.2, 5.0)
    for p in sample_vals:
        for r in sample_vals:
            for k in sample_vals:
                for s in sample_vals:
                    out = engine.evaluate(p, r, k, s, scale=5)
                    assert int(out["active_rules_count"]) >= 3, f"Dead zone at {(p, r, k, s)}"
                    assert 26.67 <= float(out["crisp_score"]) <= 93.33

    # 4. Worked example trace check
    sample = engine.evaluate(3.7220, 3.9375, 4.0835, 3.7500, scale=5, include_trace=True)
    assert len(sample["active_rules"]) == int(sample["active_rules_count"])

    report_cases = [
        ("Balanced 5, 5, 5, 5", (5.0, 5.0, 5.0, 5.0)),
        ("Balanced 4, 4, 4, 4", (4.0, 4.0, 4.0, 4.0)),
        ("Balanced 3, 3, 3, 3", (3.0, 3.0, 3.0, 3.0)),
        ("Balanced 1, 1, 1, 1", (1.0, 1.0, 1.0, 1.0)),
        ("Akademik Tinggi, Karakter SK (5,5,1,1)", (5.0, 5.0, 1.0, 1.0)),
        ("Akademik SK, Karakter Tinggi (1,1,5,5)", (1.0, 1.0, 5.0, 5.0)),
        ("Prioritas Akademik (4,4,3,3)", (4.0, 4.0, 3.0, 3.0)),
        ("Prioritas Karakter (3,3,4,4)", (3.0, 3.0, 4.0, 4.0)),
        ("Etika SK tapi Sosial SB (5,5,1,5)", (5.0, 5.0, 1.0, 5.0)),
        ("Sample Kelas (3.7220, 3.9375, 4.0835, 3.7500)", (3.7220, 3.9375, 4.0835, 3.7500)),
    ]
    report = []
    for label, vals in report_cases:
        r = engine.evaluate(*vals, scale=5)
        report.append({
            "case": label,
            "stage1_scores": r["stage1_scores"],
            "crisp_score": r["crisp_score"],
            "huruf_mutu": r["huruf_mutu"],
            "predikat": r["predikat"],
            "rekomendasi_mutu": r["rekomendasi_mutu"],
            "active_rules_count": r["active_rules_count"],
        })

    sensitivity = run_sensitivity_analysis(engine)

    print(
        json.dumps(
            {
                "status": "OK",
                "architecture": "Hierarchical Mamdani FIS (4 Inputs -> 2 Intermediate -> 1 Output)",
                "rules": {
                    "stage1a_akademik": len(engine.stage1a_rules),
                    "stage1b_karakter": len(engine.stage1b_rules),
                    "stage2_kinerja_edom": len(engine.stage2_rules),
                    "total": TOTAL_RULES_COUNT,
                },
                "sensitivity_grid_1296": sensitivity,
                "tests": report,
            },
            ensure_ascii=False,
            indent=2,
        )
    )
    print("\nSensitivity Report (1296 grid points, delta=+-0.5, threshold>=0.5):")
    print(f"{'Input':<14} | {'% Berubah (Naik)':>16} | {'% Berubah (Turun)':>17}")
    print("-" * 53)
    for cat_name in CATEGORIES:
        s_row = sensitivity[cat_name]
        print(
            f"{cat_name:<14} | {s_row['pct_changed_up']:>15.2f}% | {s_row['pct_changed_down']:>16.2f}%"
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
