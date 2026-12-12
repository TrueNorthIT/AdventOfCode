"""Offline self-check: python tests/test_build.py (no network, no pytest)."""
import json
import sys
from contextlib import redirect_stderr
from io import StringIO
from pathlib import Path
from unittest.mock import patch

ROOT = Path(__file__).resolve().parent.parent
sys.path.insert(0, str(ROOT))

import build_readme as br
from leaderboard_model import Leaderboard

board = Leaderboard.from_dict(json.loads((ROOT / "tests" / "fixture_leaderboard.json").read_text(encoding="utf-8")))

# Race chart: rebuilt final score must equal the API's local_score
series = br.score_series(board)
for m in board.members.values():
    assert series[m.id][-1][1] == m.local_score, (m.name, series[m.id], m.local_score)
    assert [p[0] for p in series[m.id]] == sorted(p[0] for p in series[m.id]), m.name
assert series[1004] == [[series[1004][0][0], 0]]  # no stars: flat line from day 1 unlock

# Achievements: stub git so Polyglot is offline and deterministic
br.BRANCH_MAPPING = {"1001": "alice-example", "1002": "bob-example"}
files = {"alice-example": ["2025/day01/a.py", "2025/day02/b.cs", "2025/day03/c.rs", "2025/README.md"],
         "bob-example": ["2025/day01/a.py"]}
br.git_list_year_files = lambda branch, year, repo_root: files.get(branch, [])

ach = {a["title"].split()[0]: [(e["name"].split()[0], e["value"]) for e in a["entries"]]
       for a in br.compute_achievements(board)}
assert ach == {
    "Polyglot": [("Alice", "3"), ("Bob", "1")],
    "Early": [("Carol", "3m"), ("Alice", "5m"), ("Bob", "10m")],
    "You": [("Bob", "2m"), ("Carol", "6m"), ("Alice", "10m")],
    "Hackerman": [("Alice", "16"), ("Bob", "13"), ("Carol", "12")],
}, ach

print("OK: score series matches local_score for", len(board.members), "members; achievements in expected order")

# Onboarding: slug and branch assignment (pure, no git)
assert br.slugify("Jane Example") == "jane-example"
assert br.slugify("MHRGA") == "mhrga"
assert br.slugify("  Zoë Example, Jr. (TN)!! ") == "zoe-example-jr-tn"
assert br.slugify("例") == "" and br.slugify(None) == ""

mapping = {"1001": "alice-example"}
existing = {"main", "2026-base", "feature/kdtree", "alice-example", "bob-example"}
members = {
    "1001": "Alice Example",       # already mapped: left alone
    "1002": "Bob Example",         # existing unmapped branch: claimed
    "1012": "Bob Example",         # same name again: branch already claimed this run
    "1003": "Jane Example",        # normal
    "1004": None,                  # anonymous
    "1005": "例",                  # slug comes out empty
    "1007": "Sam Example",         # same name twice in one run: lower id keeps the plain slug
    "1006": "Sam Example",
    "1008": "Main",                # clashes with main
    "1009": "Alice Example",       # clashes with a mapped branch
    "1010": "2026 Base",           # clashes with a base branch
}
assert br.assign_branches(members, mapping, existing) == {
    "1002": "bob-example",
    "1012": "bob-example-1012",
    "1003": "jane-example",
    "1004": "user-1004",
    "1005": "user-1005",
    "1006": "sam-example",
    "1007": "sam-example-1007",
    "1008": "main-1008",
    "1009": "alice-example-1009",
    "1010": "2026-base-1010",
}
assert br.assign_branches({"1001": "Alice Example"}, mapping, existing) == {}
assert mapping == {"1001": "alice-example"}  # input not mutated

print("OK: branch assignment")

# Webhook failures must not prevent the README build or expose the endpoint.
with patch.object(br, "WEBHOOK_ENDPOINT", "test-endpoint"), patch.object(br.requests, "post") as post:
    br.post_to_haWebhook(board)
    post.assert_called_once_with(
        "https://ha.tnapps.co.uk/api/webhook/test-endpoint",
        data=json.dumps(br.number_of_stars(board)),
        headers={"Content-Type": "application/json"},
        timeout=60,
    )
    post.return_value.raise_for_status.assert_called_once()

    for error in (br.requests.exceptions.SSLError("test-endpoint"),
                  br.requests.exceptions.Timeout("test-endpoint")):
        post.side_effect = error
        output = StringIO()
        with redirect_stderr(output):
            br.post_to_haWebhook(board)
        assert "webhook delivery failed" in output.getvalue()
        assert "test-endpoint" not in output.getvalue()

    post.side_effect = None
    post.return_value.raise_for_status.side_effect = br.requests.exceptions.HTTPError("test-endpoint")
    output = StringIO()
    with redirect_stderr(output):
        br.post_to_haWebhook(board)
    assert "webhook delivery failed" in output.getvalue()
    assert "test-endpoint" not in output.getvalue()

print("OK: webhook delivery")
