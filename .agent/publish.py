"""Step 3 of the monthly check: create exactly one issue (no Anthropic key in this step).

  python .agent/publish.py            -> "Monthly check YYYY-MM" with assessment, fact appendix and state
  python .agent/publish.py --failed   -> "Monthly check YYYY-MM failed" with the error class only

Environment: GH_TOKEN (GITHUB_TOKEN, issues: write), GITHUB_REPOSITORY, GITHUB_RUN_ID, GITHUB_SERVER_URL.
"""
from __future__ import annotations

import json
import os
import re
import sys
from datetime import datetime, timezone

from common import LABEL, OUT_DIR, STATE_MARKER, FetchError, encode_state, http_json, load_sources

MAX_ASSESSMENT_CHARS = 30_000


def neutralize(text: str) -> str:
    """Model text is derived from foreign text: no pings, no cross-repo references, no hidden blocks."""
    text = text[:MAX_ASSESSMENT_CHARS]
    text = text.replace("<!--", "&lt;!--")  # nobody but this script writes HTML comments (state marker)
    text = re.sub(r"(?<![\w`])@(?=[A-Za-z0-9])", "@​", text)  # no @mentions
    text = re.sub(r"\b([\w.-]+/[\w.-]+)#(\d+)", r"\1&#35;\2", text)  # no backlinks into other repos
    return text


def run_url() -> str:
    server = os.environ.get("GITHUB_SERVER_URL", "https://github.com")
    repo, run = os.environ.get("GITHUB_REPOSITORY", ""), os.environ.get("GITHUB_RUN_ID", "")
    return f"{server}/{repo}/actions/runs/{run}" if repo and run else "(local run)"


MODEL_SETTING = "`AGENT_MODEL` in `.github/workflows/monthly-check.yml`"


def model_notice(models: dict) -> str:
    """Visible notice written by the script (not the model): newer model of the same line or deprecation."""
    if not models or models.get("error"):
        return ""
    lines = []
    if models.get("newer"):
        newest = models["newer"][0]
        lines.append(f"Newer model of the line `{models.get('line')}` available: `{newest['id']}` "
                     f"(released {newest['released']}), configured is `{models['configured']}`.")
    if models.get("lifecycle") and models["lifecycle"] != "active":
        lines.append(f"The configured model `{models['configured']}` is `{models['lifecycle']}`"
                     + (f", retirement planned on {models['retires_at']}" if models.get("retires_at") else "") + ".")
    if not lines:
        return ""
    lines.append(f"To switch: change {MODEL_SETTING} by pull request; read the new model's migration notes first "
                 "(parameters such as `thinking`/`effort` may change).")
    return "> [!NOTE]\n" + "\n".join(f"> {line}" for line in lines) + "\n"


def model_line(models: dict) -> str:
    if not models:
        return "Model check: not run"
    if models.get("error"):
        return f"Model check: failed (`{models['error']}`), configured `{models.get('configured')}`"
    newer = ", ".join(m["id"] for m in models.get("newer", [])) or "none"
    return (f"Model: `{models['configured']}` (line {models.get('line')}, {models.get('lifecycle')}); "
            f"newer models of the line: {newer}")


def appendix(snapshot: dict, previous: dict, changes: list[str], models: dict | None = None) -> str:
    lines = ["", "---", "", "<details><summary>Facts from the script (no model)</summary>", "",
             f"Compared with: {previous['source']} (as of {previous['state'].get('collected_at', '?')})", ""]
    lines += ["**Changes:**", ""] + ([f"- `{c}`" for c in changes] or ["- none"]) + [""]
    lines += ["| Package | used | latest stable | OSV | GHSA |", "|---|---|---|---|---|"]
    for name, p in snapshot.get("packages", {}).items():
        lines.append(f"| {name} | {p.get('used')} | {p.get('latest_stable', p.get('latest_stable_error', '?'))} "
                     f"| {', '.join(p.get('osv', [])) or '–'} | {', '.join(p.get('ghsa', [])) or '–'} |")
    lines += ["", "| Source | State |", "|---|---|"]
    for key, r in snapshot.get("releases", {}).items():
        lines.append(f"| [{key}](https://github.com/{r['repo']}/releases) | {r.get('latest_tag', r.get('error'))} |")
    for key, p in snapshot.get("pages", {}).items():
        lines.append(f"| [{key}]({p['url']}) | {', '.join(p.get('versions', [])) or p.get('error', 'links: ' + str(len(p.get('links', []))))} |")
    up = snapshot.get("upstream", {})
    lines += ["", f"Original: archived={up.get('archived')}, latest release {up.get('latest_release')}, "
              f"NuGet {json.dumps(up.get('nuget', {}), ensure_ascii=False)}", "", model_line(models or {}), "",
              f"Run: {run_url()}", "", "</details>"]
    return "\n".join(lines)


def create_issue(title: str, body: str) -> None:
    repo = os.environ.get("GITHUB_REPOSITORY") or load_sources()["fork"]["repo"]
    issue = http_json(f"https://api.github.com/repos/{repo}/issues", method="POST", github=True,
                      body={"title": title, "body": body, "labels": [LABEL]})
    print(f"Issue #{issue['number']} created.")


def main() -> int:
    month = datetime.now(timezone.utc).strftime("%Y-%m")
    try:
        if "--failed" in sys.argv:
            error_file = OUT_DIR / "error.json"
            error = json.loads(error_file.read_text(encoding="utf-8")) if error_file.exists() else {}
            body = ("The monthly check run failed. No report was created.\n\n"
                    f"- Step: {error.get('step', 'unknown (see run)')}\n"
                    f"- Error class: `{error.get('class', 'unknown')}`"
                    + (f" (HTTP {error['status']})" if error.get("status") else "") + "\n"
                    f"- Run: {run_url()}\n\n"
                    "Typical causes: secret `ANTHROPIC_API_KEY` not created (`SecretMissing`) or invalid "
                    "(`AuthenticationError`), credit or limit exhausted (`RateLimitError`, `PermissionDeniedError`), "
                    "source unreachable.")
            create_issue(f"Monthly check {month} failed", body)
            return 0
        snapshot = json.loads((OUT_DIR / "snapshot.json").read_text(encoding="utf-8"))
        previous = json.loads((OUT_DIR / "previous.json").read_text(encoding="utf-8"))
        changes = json.loads((OUT_DIR / "changes.json").read_text(encoding="utf-8"))
        assessment = neutralize((OUT_DIR / "assessment.md").read_text(encoding="utf-8"))
        models_file = OUT_DIR / "models.json"
        models = json.loads(models_file.read_text(encoding="utf-8")) if models_file.exists() else {}
        notice = model_notice(models)
        body = (f"{notice + chr(10) if notice else ''}{assessment}\n{appendix(snapshot, previous, changes, models)}\n\n"
                f"<!-- {STATE_MARKER} {encode_state(snapshot)} -->\n")
        create_issue(f"Monthly check {month}", body)
        return 0
    except FetchError as e:
        print(f"Could not create the issue: {e}", file=sys.stderr)
        return 1


if __name__ == "__main__":
    sys.exit(main())
