#!/usr/bin/env python3
"""Open one GitHub issue per new Twitch Developers changelog entry (#99).

Reads the official Markdown rendering of https://dev.twitch.tv/docs/change-log/
(the RSS feed carries the same entries as HTML), finds entries newer than the
latest "Twitch Developers update YYYY-MM-DD" issue, and files one issue per
entry in the maintainer's existing format: that title, the entry text as the
body, and every top-level bullet turned into a checklist item.

Dry run is the default; pass --apply to create issues. Idempotent: an entry
whose title already exists (any state) is never filed again.

Dependency-free (Python standard library only). With --apply, GITHUB_TOKEN
needs only `issues: write`.

Usage: track-changelog.py [--apply] [--repo OWNER/REPO] [--parent N]
                          [--since YYYY-MM-DD] [--changelog PATH-OR-URL]
                          [--issues-json PATH]
"""
from __future__ import annotations

import argparse
import datetime as dt
import json
import os
import re
import sys
import urllib.request
from dataclasses import dataclass

CHANGELOG_URL = "https://dev.twitch.tv/docs/change-log.md"
DEFAULT_REPO = "Yoyoyopo5/TwitchySharp"
DEFAULT_PARENT = 98
TITLE_PREFIX = "Twitch Developers update "
API = "https://api.github.com"

# The maintainer's titles use U+2011 (non-breaking hyphen) inside the date.
NB_HYPHEN = "‑"
_DASHES = "‐‑‒–—−"
_TITLE_RE = re.compile(
    r"^\s*Twitch Developers update\s+(\d{4})[-" + _DASHES + r"](\d{2})[-" + _DASHES + r"](\d{2})\s*$",
    re.IGNORECASE,
)
_ENTRY_RE = re.compile(r"^###\s+(\d{4}-\d{2}-\d{2})\b.*$", re.MULTILINE)
_HEADING_RE = re.compile(r"^#{1,3}\s", re.MULTILINE)
_BULLET_RE = re.compile(r"^[-*+]\s+(?!\[[ xX]\])")


@dataclass(frozen=True)
class Entry:
    date: dt.date
    body: str

    @property
    def title(self) -> str:
        return TITLE_PREFIX + self.date.isoformat().replace("-", NB_HYPHEN)


def parse_title_date(title: str) -> dt.date | None:
    """Return the date of a 'Twitch Developers update <date>' title, else None."""
    m = _TITLE_RE.match(title)
    if not m:
        return None
    try:
        return dt.date(int(m[1]), int(m[2]), int(m[3]))
    except ValueError:
        return None


def normalize_title(title: str) -> str:
    """Canonical form for duplicate detection (dash variants and case ignored)."""
    d = parse_title_date(title)
    return d.isoformat() if d else " ".join(title.split()).casefold()


def transform_body(markdown: str) -> str:
    """Make a changelog entry read like the maintainer's issues.

    Links drop the '.md' suffix Twitch's Markdown rendering adds, and each
    top-level bullet becomes an unchecked checklist item.
    """
    text = re.sub(r"(https://(?:dev|help)\.twitch\.tv/[^\s)]*?)\.md(?=[#)\s]|$)", r"\1", markdown)
    lines = []
    for line in text.strip().splitlines():
        lines.append(_BULLET_RE.sub("- [ ] ", line))
    return "\n".join(lines).strip() + "\n"


def parse_changelog(markdown: str) -> list[Entry]:
    """Parse '### YYYY-MM-DD' entries, newest first as published."""
    entries: list[Entry] = []
    matches = list(_ENTRY_RE.finditer(markdown))
    for i, m in enumerate(matches):
        start = m.end()
        end = matches[i + 1].start() if i + 1 < len(matches) else len(markdown)
        nxt = _HEADING_RE.search(markdown, start, end)
        if nxt:
            end = nxt.start()
        try:
            date = dt.date.fromisoformat(m[1])
        except ValueError:
            continue
        body = markdown[start:end].strip()
        if body:
            entries.append(Entry(date, transform_body(body)))
    return entries


def latest_tracked(titles: list[str]) -> dt.date | None:
    dates = [d for d in map(parse_title_date, titles) if d]
    return max(dates) if dates else None


def select_new(entries: list[Entry], titles: list[str], since: dt.date | None) -> list[Entry]:
    """Entries newer than the latest tracked date and not already filed, oldest first."""
    cutoff = since or latest_tracked(titles)
    if cutoff is None:
        raise ValueError("no existing 'Twitch Developers update' issue found; pass --since YYYY-MM-DD")
    existing = {normalize_title(t) for t in titles}
    seen: set[str] = set()
    new = []
    for e in entries:
        key = normalize_title(e.title)
        if e.date > cutoff and key not in existing and key not in seen:
            seen.add(key)
            new.append(e)
    return sorted(new, key=lambda e: e.date)


def _http(url: str, token: str | None = None, method: str = "GET", payload: dict | None = None):
    headers = {"User-Agent": "TwitchySharp-changelog-tracker", "Accept": "application/vnd.github+json"}
    if token:
        headers["Authorization"] = f"Bearer {token}"
    data = None
    if payload is not None:
        data = json.dumps(payload).encode()
        headers["Content-Type"] = "application/json"
    req = urllib.request.Request(url, data=data, headers=headers, method=method)
    with urllib.request.urlopen(req, timeout=60) as resp:
        return json.load(resp)


def fetch_text(source: str) -> str:
    if re.match(r"https?://", source):
        req = urllib.request.Request(source, headers={"User-Agent": "TwitchySharp-changelog-tracker"})
        with urllib.request.urlopen(req, timeout=60) as resp:
            return resp.read().decode("utf-8")
    with open(source, encoding="utf-8") as f:
        return f.read()


def fetch_issue_titles(repo: str, token: str | None) -> list[str]:
    """Titles of all issues (open and closed, pull requests excluded)."""
    titles: list[str] = []
    page = 1
    while True:
        batch = _http(f"{API}/repos/{repo}/issues?state=all&per_page=100&page={page}", token)
        titles += [i["title"] for i in batch if "pull_request" not in i]
        if len(batch) < 100:
            return titles
        page += 1


def create_issue(repo: str, token: str, entry: Entry) -> dict:
    return _http(f"{API}/repos/{repo}/issues", token, "POST", {"title": entry.title, "body": entry.body})


def attach_sub_issue(repo: str, token: str, parent: int, issue_id: int) -> None:
    _http(f"{API}/repos/{repo}/issues/{parent}/sub_issues", token, "POST", {"sub_issue_id": issue_id})


def main(argv: list[str] | None = None) -> int:
    p = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    p.add_argument("--apply", action="store_true", help="create issues (default is a dry run)")
    p.add_argument("--repo", default=os.environ.get("GITHUB_REPOSITORY", DEFAULT_REPO))
    p.add_argument("--parent", type=int, default=DEFAULT_PARENT, help="tracking issue to attach sub-issues to (0 disables)")
    p.add_argument("--since", type=dt.date.fromisoformat, help="override the latest tracked date")
    p.add_argument("--changelog", default=CHANGELOG_URL, help="changelog Markdown URL or file")
    p.add_argument("--issues-json", help="read existing issue titles from this JSON file instead of the API")
    args = p.parse_args(argv)

    token = os.environ.get("GITHUB_TOKEN")
    if args.apply and not token:
        print("--apply requires GITHUB_TOKEN", file=sys.stderr)
        return 2

    entries = parse_changelog(fetch_text(args.changelog))
    if not entries:
        print("No changelog entries parsed; the page format may have changed.", file=sys.stderr)
        return 1
    if args.issues_json:
        with open(args.issues_json, encoding="utf-8") as f:
            titles = [i["title"] if isinstance(i, dict) else i for i in json.load(f)]
    else:
        titles = fetch_issue_titles(args.repo, token)

    cutoff = args.since or latest_tracked(titles)
    new = select_new(entries, titles, args.since)
    mode = "APPLY" if args.apply else "DRY RUN"
    print(f"[{mode}] {args.repo}: {len(entries)} changelog entries, latest tracked {cutoff}, {len(new)} new")
    for e in new:
        print(f"\n=== Would file: {e.title}" if not args.apply else f"\n=== Filing: {e.title}")
        print(e.body)
        if args.apply:
            issue = create_issue(args.repo, token, e)
            print(f"Created #{issue['number']}: {issue['html_url']}")
            if args.parent:
                try:
                    attach_sub_issue(args.repo, token, args.parent, issue["id"])
                except Exception as ex:  # best effort; the issue itself is filed
                    print(f"warning: could not attach #{issue['number']} to #{args.parent}: {ex}", file=sys.stderr)
    return 0


if __name__ == "__main__":
    sys.exit(main())
