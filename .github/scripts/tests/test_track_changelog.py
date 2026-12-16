"""Unit tests for ../track-changelog.py. Run: python3 -m unittest discover -s .github/scripts/tests"""
import datetime as dt
import importlib.util
import io
import json
import tempfile
import sys
import unittest
from contextlib import redirect_stdout
from pathlib import Path

HERE = Path(__file__).resolve().parent
_spec = importlib.util.spec_from_file_location("track_changelog", HERE.parent / "track-changelog.py")
tc = importlib.util.module_from_spec(_spec)
sys.modules["track_changelog"] = tc
_spec.loader.exec_module(tc)

FIXTURE = HERE / "fixtures" / "change-log.md"
NBH = "‑"


def title(date: str) -> str:
    return "Twitch Developers update " + date.replace("-", NBH)


class ParseTitleTests(unittest.TestCase):
    def test_maintainer_title_with_non_breaking_hyphens(self):
        self.assertEqual(tc.parse_title_date(title("2026-12-10")), dt.date(2026, 12, 10))

    def test_ascii_hyphens_and_capital_update(self):
        self.assertEqual(tc.parse_title_date("Twitch Developers Update 2026-09-16"), dt.date(2026, 9, 16))

    def test_unrelated_titles_are_ignored(self):
        self.assertIsNone(tc.parse_title_date("Ongoing API Tracking Maintenence needs automatic updates"))
        self.assertIsNone(tc.parse_title_date("Twitch Developers update 2026-13-40"))

    def test_normalize_matches_dash_and_case_variants(self):
        self.assertEqual(tc.normalize_title(title("2026-12-10")), tc.normalize_title("twitch developers UPDATE 2026-12-10"))


class ParseChangelogTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.entries = tc.parse_changelog(FIXTURE.read_text(encoding="utf-8"))
        cls.by_date = {e.date.isoformat(): e for e in cls.entries}

    def test_parses_entries_in_published_order(self):
        self.assertEqual([e.date.isoformat() for e in self.entries],
                         ["2026-12-14", "2026-12-11", "2026-12-10", "2026-11-25", "2025-12-19"])

    def test_entry_stops_at_year_heading(self):
        body = self.by_date["2026-11-25"].body
        self.assertIn("Godot plugin", body)
        self.assertNotIn("## 2025", body)

    def test_title_uses_non_breaking_hyphens(self):
        self.assertEqual(self.by_date["2026-12-10"].title, title("2026-12-10"))

    def test_md_suffix_removed_from_links_but_anchors_kept(self):
        body = self.by_date["2026-12-11"].body
        self.assertIn("(https://dev.twitch.tv/docs/api/reference/subscriptions#get-broadcaster-subscriptions)", body)
        self.assertNotIn(".md", body)

    def test_top_level_bullets_become_checklist(self):
        body = self.by_date["2026-12-11"].body
        self.assertEqual(body.count("- [ ] "), 5)
        body = self.by_date["2026-12-10"].body  # '*' bullets
        self.assertEqual(body.count("- [ ] [Create Custom Power-up]"), 1)
        self.assertNotIn("\n* ", body)

    def test_nested_bullets_are_not_checklist_items(self):
        body = self.by_date["2025-12-19"].body
        self.assertIn("\n  * 2k video", body)

    def test_entry_without_bullets_is_plain_text(self):
        body = self.by_date["2026-12-14"].body
        self.assertNotIn("[ ]", body)
        self.assertTrue(body.startswith("Broadcasters can now"))

    def test_no_entries_in_unrelated_text(self):
        self.assertEqual(tc.parse_changelog("# Title\n\nnothing here\n"), [])


class SelectNewTests(unittest.TestCase):
    def setUp(self):
        self.entries = tc.parse_changelog(FIXTURE.read_text(encoding="utf-8"))

    def test_only_entries_after_latest_tracked_oldest_first(self):
        new = tc.select_new(self.entries, [title("2026-11-25"), "Some other issue"], None)
        self.assertEqual([e.date.isoformat() for e in new], ["2026-12-10", "2026-12-11", "2026-12-14"])

    def test_nothing_new_when_up_to_date(self):
        self.assertEqual(tc.select_new(self.entries, [title("2026-12-14")], None), [])

    def test_never_duplicates_existing_title_even_if_newer_than_cutoff(self):
        titles = [title("2026-11-25"), "Twitch Developers update 2026-12-11"]
        new = tc.select_new(self.entries, titles, dt.date(2026, 11, 25))
        self.assertEqual([e.date.isoformat() for e in new], ["2026-12-10", "2026-12-14"])

    def test_entries_older_than_latest_tracked_are_skipped(self):
        new = tc.select_new(self.entries, [title("2026-11-25"), title("2026-12-11")], None)
        self.assertEqual([e.date.isoformat() for e in new], ["2026-12-14"])

    def test_since_overrides_cutoff(self):
        new = tc.select_new(self.entries, [], dt.date(2026, 12, 10))
        self.assertEqual([e.date.isoformat() for e in new], ["2026-12-11", "2026-12-14"])

    def test_no_tracked_issue_and_no_since_is_an_error(self):
        with self.assertRaises(ValueError):
            tc.select_new(self.entries, ["unrelated"], None)


class MainDryRunTests(unittest.TestCase):
    def run_main(self, titles, *extra):
        with tempfile.TemporaryDirectory() as d:
            p = Path(d) / "issues.json"
            p.write_text(json.dumps([{"title": t} for t in titles]), encoding="utf-8")
            out = io.StringIO()
            with redirect_stdout(out):
                rc = tc.main(["--changelog", str(FIXTURE), "--issues-json", str(p), *extra])
        return rc, out.getvalue()

    def test_dry_run_prints_and_does_not_need_a_token(self):
        rc, out = self.run_main([title("2026-12-10")])
        self.assertEqual(rc, 0)
        self.assertIn("[DRY RUN]", out)
        self.assertIn("Would file: " + title("2026-12-11"), out)
        self.assertIn("Would file: " + title("2026-12-14"), out)
        self.assertNotIn("Would file: " + title("2026-12-10"), out)

    def test_apply_without_token_fails(self):
        import os
        old = os.environ.pop("GITHUB_TOKEN", None)
        try:
            rc, _ = self.run_main([title("2026-12-10")], "--apply")
        finally:
            if old is not None:
                os.environ["GITHUB_TOKEN"] = old
        self.assertEqual(rc, 2)


if __name__ == "__main__":
    unittest.main()
