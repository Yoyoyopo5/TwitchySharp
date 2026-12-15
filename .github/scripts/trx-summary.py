#!/usr/bin/env python3
"""Summarise TRX test results into Markdown (for $GITHUB_STEP_SUMMARY).

Usage: trx-summary.py <results-dir> [--non-blocking <project-name>...]
Exits non-zero if any blocking TRX file reports a failed test or none exist.
"""
import sys
import xml.etree.ElementTree as ET
from pathlib import Path

NS = {"t": "http://microsoft.com/schemas/VisualStudio/TeamTest/2010"}


def main() -> int:
    root = Path(sys.argv[1])
    args = sys.argv[2:]
    non_blocking = set(args[1:]) if args[:1] == ["--non-blocking"] else set()
    files = sorted(root.rglob("*.trx"))
    print("## Test results\n")
    if not files:
        print("No TRX files were produced.")
        return 1

    print("| Test project | Total | Passed | Failed | Skipped |")
    print("|---|---:|---:|---:|---:|")
    failed_total = 0
    failures: list[str] = []
    for f in files:
        tree = ET.parse(f)
        c = tree.getroot().find("t:ResultSummary/t:Counters", NS)
        total, passed, failed = (int(c.get(k, 0)) for k in ("total", "passed", "failed"))
        skipped = total - passed - failed
        if f.stem not in non_blocking:
            failed_total += failed
        label = f.stem
        print(f"| {label}{' (non-blocking)' if f.stem in non_blocking else ''} | {total} | {passed} | {failed} | {skipped} |")
        for r in tree.getroot().iterfind("t:Results/t:UnitTestResult", NS):
            if r.get("outcome") == "Failed":
                failures.append(f"{f.stem}: {r.get('testName')}")
    if failures:
        print("\n### Failed tests\n")
        for line in failures:
            print(f"- `{line}`")
    return 1 if failed_total else 0


if __name__ == "__main__":
    sys.exit(main())
