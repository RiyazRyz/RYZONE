from pathlib import Path

WORKFLOW = Path(__file__).resolve().parents[4] / ".github/workflows/mystery-worlds-level1-production-gate.yml"
source = WORKFLOW.read_text(encoding="utf-8")
marker = "      - name: Enforce Level 1 art provenance and licence intake gate"
start = source.index(marker)
end = source.find("\n      - name:", start + len(marker))
step = source[start:end if end != -1 else None]
assert "validate_level1_asset_provenance.py" in step
assert "continue-on-error:" not in step, "provenance gate must fail the job when intake is incomplete"
assert "shell: bash" in step
print("PASS: provenance intake is a blocking workflow gate; validator failures cannot be masked.")
print("LIMIT: this checks workflow configuration only; actual manifests and legal rights require separate review.")
