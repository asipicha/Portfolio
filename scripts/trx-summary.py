"""Report actual TRX counts and reject missing or incomplete execution."""
import pathlib
import sys
import xml.etree.ElementTree as ET

root = pathlib.Path(sys.argv[1])
suite = sys.argv[2]
expected = {"Selenium": 26, "Playwright": 13, "Api": 7}[suite]
counts = dict.fromkeys(("total", "executed", "passed", "failed", "error", "notExecuted", "timeout", "aborted"), 0)
reports = sorted(root.rglob("*.trx"))
print(f"## {suite} test evidence")
if not reports:
    print("No TRX report was generated. Execution is not verified.")
    sys.exit(1)
for report in reports:
    counters = ET.parse(report).getroot().find(".//{*}Counters")
    if counters is None:
        print(f"Missing counters in {report.name}")
        sys.exit(1)
    for key in counts:
        counts[key] += int(counters.get(key, "0"))
print("| Metric | Actual |\n|---|---:|")
for key, value in counts.items():
    print(f"| {key} | {value} |")
print(f"| Expected tests | {expected} |")
if counts["total"] != expected or counts["passed"] != expected:
    print("Not all expected tests passed. Inspect artifacts and logs.")
    sys.exit(1)
print("All expected tests passed in this run.")
