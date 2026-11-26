#!/usr/bin/env python3
"""Mamdani Fuzzy Inference System for Mutu (EDOM).

Implements the exact specification from:
- design_input_output_pbl_fuzzy_edom.md (4 Likert [1..5] inputs, 1 EDOM [20..100] output)
- fuzzy_edom_rules.md (complete 625-rule Mamdani table: 5^4 combinations)

Zero third-party dependencies (Python 3 standard library only) so the .NET WinForms
application can execute it reliably on any machine with Python 3 installed.

CLI usage:
    Single evaluation:
        python fuzzy_mamdani_edom.py --ped 4.5 --pro 4.2 --kep 4.8 --sos 4.0
        python fuzzy_mamdani_edom.py --ped 90 --pro 84 --kep 96 --sos 80 --scale 100

    Batch JSON mode (stdin -> stdout):
        python fuzzy_mamdani_edom.py --batch
        Input JSON:  [{"id": 1, "pedagogik": 4.5, "profesional": 4.2, "kepribadian": 4.8, "sosial": 4.0, "scale": 5}]
        Output JSON: [{"id": 1, "crisp_score": 84.12, ...}]
"""

from __future__ import annotations

import argparse
import json
import re
import sys
from decimal import Decimal, ROUND_HALF_UP
from pathlib import Path
from typing import Dict, Iterable, List, Optional, Tuple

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

# Input membership functions on Likert scale [1.0, 5.0]
INPUT_MF_PARAMS: Dict[str, Tuple[float, float, float]] = {
    "Sangat_Kurang": (1.0, 1.0, 2.0),  # Segitiga Kanan
    "Kurang": (1.0, 2.0, 3.0),         # Segitiga
    "Cukup": (2.0, 3.0, 4.0),          # Segitiga
    "Baik": (3.0, 4.0, 5.0),           # Segitiga
    "Sangat_Baik": (4.0, 5.0, 5.0),    # Segitiga Kiri
}

# Output membership functions on EDOM scale [20.0, 100.0]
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

RULE_ROW_PATTERN = re.compile(
    r"^\|\s*#(\d+)\s*\|\s*(\w+)\s*\|\s*(\w+)\s*\|\s*(\w+)\s*\|\s*(\w+)\s*\|\s*(\w+)\s*\|$"
)

RuleKey = Tuple[str, str, str, str]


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


def find_default_rules_path() -> Path:
    script_dir = Path(__file__).resolve().parent
    candidates = [
        script_dir / "fuzzy_edom_rules.md",
        script_dir.parent / "fuzzy_edom_rules.md",
        script_dir.parent.parent / "fuzzy_edom_rules.md",
        Path.cwd() / "fuzzy_edom_rules.md",
    ]
    for candidate in candidates:
        if candidate.is_file():
            return candidate
    raise FileNotFoundError(
        "Berkas aturan fuzzy_edom_rules.md tidak ditemukan. "
        "Pastikan fuzzy_edom_rules.md tersedia di direktori proyek atau berikan argumen --rules."
    )


def load_rules(rules_path: Optional[Path] = None) -> Dict[RuleKey, Tuple[int, str]]:
    """Parses and validates all 625 Mamdani rules from fuzzy_edom_rules.md."""
    path = rules_path if rules_path is not None else find_default_rules_path()
    if not path.is_file():
        raise FileNotFoundError(f"Berkas aturan tidak ditemukan: {path}")

    valid_terms = set(TERMS)
    rules: Dict[RuleKey, Tuple[int, str]] = {}

    with path.open("r", encoding="utf-8") as fh:
        for line_no, raw_line in enumerate(fh, start=1):
            line = raw_line.strip()
            match = RULE_ROW_PATTERN.match(line)
            if not match:
                continue

            rule_no_str, ped, pro, kep, sos, out_term = match.groups()
            for token in (ped, pro, kep, sos, out_term):
                if token not in valid_terms:
                    raise ValueError(
                        f"Kategori fuzzy tidak dikenal '{token}' pada {path}:{line_no}"
                    )

            key: RuleKey = (ped, pro, kep, sos)
            if key in rules:
                raise ValueError(
                    f"Aturan duplikat ditemukan untuk kombinasi {key} pada {path}:{line_no}"
                )
            rules[key] = (int(rule_no_str), out_term)

    expected = len(TERMS) ** 4  # 625
    if len(rules) != expected:
        raise ValueError(
            f"Jumlah aturan tidak lengkap di {path}: ditemukan {len(rules)}, seharusnya {expected}."
        )

    return rules


def fuzzify_input(likert_value: float) -> Dict[str, float]:
    """Computes membership degrees for all 5 linguistic terms on Likert [1..5]."""
    x = clamp(float(likert_value), 1.0, 5.0)
    return {
        term: trimf(x, a, b, c)
        for term, (a, b, c) in INPUT_MF_PARAMS.items()
    }


def resolve_dominant_output_term(crisp_score: float) -> str:
    """Determines the output linguistic term with highest membership at crisp_score."""
    best_term = "Sangat_Kurang"
    best_mu = -1.0
    for term in TERMS:
        a, b, c = OUTPUT_MF_PARAMS[term]
        mu = trimf(crisp_score, a, b, c)
        # On exact tie at crossover boundaries (30, 50, 70, 90), prefer the higher term
        if mu >= best_mu:
            best_mu = mu
            best_term = term
    return best_term


class MamdaniEdomEngine:
    """Mamdani Fuzzy Inference Engine for 4-pillar EDOM evaluation."""

    def __init__(
        self,
        rules_path: Optional[Path] = None,
        integration_step: float = DEFAULT_INTEGRATION_STEP,
    ) -> None:
        self.rules_path: Path = rules_path if rules_path is not None else find_default_rules_path()
        self.rules: Dict[RuleKey, Tuple[int, str]] = load_rules(self.rules_path)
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

    def evaluate(
        self,
        pedagogik: float,
        profesional: float,
        kepribadian: float,
        sosial: float,
        scale: int = 5,
        include_trace: bool = False,
    ) -> Dict[str, object]:
        ped = normalize_input_to_likert(pedagogik, scale)
        pro = normalize_input_to_likert(profesional, scale)
        kep = normalize_input_to_likert(kepribadian, scale)
        sos = normalize_input_to_likert(sosial, scale)

        # 1. Fuzzification
        mu_ped = fuzzify_input(ped)
        mu_pro = fuzzify_input(pro)
        mu_kep = fuzzify_input(kep)
        mu_sos = fuzzify_input(sos)

        active_ped = [(t, v) for t, v in mu_ped.items() if v > 0.0]
        active_pro = [(t, v) for t, v in mu_pro.items() if v > 0.0]
        active_kep = [(t, v) for t, v in mu_kep.items() if v > 0.0]
        active_sos = [(t, v) for t, v in mu_sos.items() if v > 0.0]

        # 2. Inference (Mamdani MIN implication) + Aggregation (MAX composition)
        output_agg: Dict[str, float] = {term: 0.0 for term in TERMS}
        active_rules_count = 0
        fired_rules: List[Dict[str, object]] = []

        for t_ped, v_ped in active_ped:
            for t_pro, v_pro in active_pro:
                m1 = v_ped if v_ped < v_pro else v_pro
                for t_kep, v_kep in active_kep:
                    m2 = m1 if m1 < v_kep else v_kep
                    for t_sos, v_sos in active_sos:
                        alpha = m2 if m2 < v_sos else v_sos
                        if alpha <= 0.0:
                            continue
                        active_rules_count += 1
                        rule_no, out_term = self.rules[(t_ped, t_pro, t_kep, t_sos)]
                        if alpha > output_agg[out_term]:
                            output_agg[out_term] = alpha
                        if include_trace:
                            fired_rules.append({
                                "rule_number": rule_no,
                                "pedagogik": TERM_LABELS[t_ped],
                                "profesional": TERM_LABELS[t_pro],
                                "kepribadian": TERM_LABELS[t_kep],
                                "sosial": TERM_LABELS[t_sos],
                                "output": TERM_LABELS[out_term],
                                "alpha": round_half_up(alpha, 4),
                            })

        # 3. Defuzzification (Centroid / Center of Area via trapezoidal integration)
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

        payload: Dict[str, object] = {
            "crisp_score": crisp_score,
            "fuzzy_term": dominant_term,
            "predikat": TERM_LABELS[dominant_term],
            "huruf_mutu": TERM_GRADES[dominant_term],
            "active_rules_count": active_rules_count,
            "input_likert": {
                "pedagogik": round_half_up(ped, 4),
                "profesional": round_half_up(pro, 4),
                "kepribadian": round_half_up(kep, 4),
                "sosial": round_half_up(sos, 4),
            },
            "output_aggregation": {
                term: round_half_up(val, 4) for term, val in output_agg.items()
            },
        }

        if include_trace:
            fired_rules.sort(key=lambda r: (-float(r["alpha"]), int(r["rule_number"])))
            # Downsample aggregated output curve every 0.5 units (161 points) for crisp plotting
            stride = max(1, int(round(0.5 / self.step)))
            curve_points = [
                [round_half_up(z_grid[i], 2), round_half_up(mu_agg[i], 4)]
                for i in range(0, n, stride)
            ]
            if curve_points[-1][0] != OUTPUT_DOMAIN_MAX:
                curve_points.append([OUTPUT_DOMAIN_MAX, round_half_up(mu_agg[-1], 4)])

            payload["input_memberships"] = {
                "pedagogik": {t: round_half_up(v, 4) for t, v in mu_ped.items()},
                "profesional": {t: round_half_up(v, 4) for t, v in mu_pro.items()},
                "kepribadian": {t: round_half_up(v, 4) for t, v in mu_kep.items()},
                "sosial": {t: round_half_up(v, 4) for t, v in mu_sos.items()},
            }
            payload["active_rules"] = fired_rules
            payload["defuzzification"] = {
                "method": "Centroid (Center of Area)",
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
        description="Mamdani Fuzzy Inference Engine untuk Evaluasi Dosen Oleh Mahasiswa (Mutu EDOM)."
    )
    parser.add_argument("--rules", type=str, default=None, help="Path ke fuzzy_edom_rules.md")
    parser.add_argument("--batch", action="store_true", help="Baca array JSON dari stdin dan tulis hasil JSON ke stdout")
    parser.add_argument("--ped", type=float, help="Nilai Kompetensi Pedagogik")
    parser.add_argument("--pro", type=float, help="Nilai Kompetensi Profesional")
    parser.add_argument("--kep", type=float, help="Nilai Kompetensi Kepribadian")
    parser.add_argument("--sos", type=float, help="Nilai Kompetensi Sosial")
    parser.add_argument("--scale", type=int, choices=(5, 100), default=5, help="Skala input: 5 (Likert 1-5) atau 100 (Indeks 20-100)")
    parser.add_argument("--trace", action="store_true", help="Sertakan derajat keanggotaan input, aturan aktif, dan kurva agregasi untuk visualisasi")
    parser.add_argument("--self-test", action="store_true", help="Jalankan verifikasi internal 625 aturan & titik uji Mamdani")
    return parser


def run_self_test(engine: MamdaniEdomEngine) -> int:
    assert len(engine.rules) == 625, f"Expected 625 rules, got {len(engine.rules)}"

    boundary_cases = [
        ("Minimum (1,1,1,1)", (1.0, 1.0, 1.0, 1.0), 26.67, "Sangat Kurang"),
        ("Kurang (2,2,2,2)", (2.0, 2.0, 2.0, 2.0), 40.00, "Kurang"),
        ("Cukup (3,3,3,3)", (3.0, 3.0, 3.0, 3.0), 60.00, "Cukup"),
        ("Baik (4,4,4,4)", (4.0, 4.0, 4.0, 4.0), 80.00, "Baik"),
        ("Maksimum (5,5,5,5)", (5.0, 5.0, 5.0, 5.0), 93.33, "Sangat Baik"),
    ]

    report = []
    for label, (ped, pro, kep, sos), expected_score, expected_pred in boundary_cases:
        res = engine.evaluate(ped, pro, kep, sos, scale=5)
        assert abs(float(res["crisp_score"]) - expected_score) <= 0.02, (
            f"{label}: expected {expected_score}, got {res['crisp_score']}"
        )
        assert res["predikat"] == expected_pred, (
            f"{label}: expected predikat '{expected_pred}', got '{res['predikat']}'"
        )
        report.append({"case": label, "crisp_score": res["crisp_score"], "predikat": res["predikat"], "huruf_mutu": res["huruf_mutu"]})

    # Mixed realistic cases
    mixed_cases = [
        ("Mixed tinggi (4.66, 4.63, 4.67, 4.67)", (4.66, 4.63, 4.67, 4.67)),
        ("Mixed sedang (3.5, 4.0, 3.8, 3.2)", (3.5, 4.0, 3.8, 3.2)),
        ("Mixed rendah (1.8, 2.4, 2.0, 2.5)", (1.8, 2.4, 2.0, 2.5)),
        ("Scale 100 (92, 88, 94, 90)", (92.0, 88.0, 94.0, 90.0)),
    ]
    for label, vals in mixed_cases:
        scale = 100 if "Scale 100" in label else 5
        res = engine.evaluate(*vals, scale=scale)
        assert OUTPUT_DOMAIN_MIN <= float(res["crisp_score"]) <= OUTPUT_DOMAIN_MAX
        report.append({"case": label, "crisp_score": res["crisp_score"], "predikat": res["predikat"], "huruf_mutu": res["huruf_mutu"], "active_rules": res["active_rules_count"]})

    print(json.dumps({"status": "OK", "rules_loaded": len(engine.rules), "tests": report}, ensure_ascii=False, indent=2))
    return 0


def main(argv: Optional[List[str]] = None) -> int:
    parser = build_arg_parser()
    args = parser.parse_args(argv)

    rules_path = Path(args.rules) if args.rules else None
    engine = MamdaniEdomEngine(rules_path=rules_path)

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
