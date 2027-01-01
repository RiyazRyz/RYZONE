from pathlib import Path

WORKFLOW = Path(__file__).resolve().parents[4] / ".github/workflows/mystery-worlds-level1-production-gate.yml"
source = WORKFLOW.read_text(encoding="utf-8")

def step(name):
    marker = f"      - name: {name}"
    start = source.index(marker)
    end = source.find("\n      - name:", start + len(marker))
    return source[start:end if end != -1 else None]

provenance = step("Evaluate Level 1 art provenance and licence intake gate")
assets = step("Check production asset package completeness")
final_gate = step("Enforce final Level 1 production blockers")

assert "validate_level1_asset_provenance.py" in provenance
assert "id: provenance_gate" in provenance
assert "continue-on-error: true" in provenance, "allow later diagnostics to run; final aggregate must enforce failure"
assert "id: production_assets" in assets
assert "continue-on-error: true" in assets
assert "steps.provenance_gate.outcome" in final_gate
assert "steps.production_assets.outcome" in final_gate
assert 'exit 1' in final_gate
assert "if: always()" in final_gate
print("PASS: provenance and asset failures are aggregated in a final always-run blocking gate.")
print("LIMIT: workflow contract only; actual manifests, legal rights, assets, and Unity acceptance require separate review.")
