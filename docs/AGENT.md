# Monthly check — the fork's review agent

A workflow (`.github/workflows/monthly-check.yml`) checks the fork once a month for **changes to the standards** and
**known vulnerabilities** and creates **exactly one issue**: "Monthly check YYYY-MM" (label `monthly-check`), on
failure "Monthly check YYYY-MM failed". It never pushes, never merges and never changes code.

## Steps

| Step | Script | Secret in the step | What happens |
|---|---|---|---|
| Install | `pip --require-hashes` | none | Anthropic SDK from `.agent/requirements.txt`, wheels only, fixed hashes |
| Collect | `.agent/collect.py` | `GITHUB_TOKEN` (read) | Fixed queries, no model; writes `.agent-out/` |
| Assess | `.agent/assess.py` | `ANTHROPIC_API_KEY` | **one** Messages API call without tools; no call if nothing changed |
| Issue | `.agent/publish.py` | `GITHUB_TOKEN` (`issues: write`) | Issue = assessment + fact appendix + state |
| Failure | `.agent/publish.py --failed` | `GITHUB_TOKEN` | Issue with the error class, without message texts |

### What is read (`.agent/sources.json`)

- **Own state on `main`:** package references of the four project files; counts of the XML readers
  (`new XmlDocument`, `DtdProcessing.Prohibit`, `XmlResolver = null`, `ReadToEnd`).
- **Packages:** latest stable version (nuget.org), vulnerabilities per used version at
  [OSV](https://api.osv.dev/v1/query) (ecosystem `NuGet`) and in the GitHub Advisory Database.
- **Original:** archived?, latest release, security advisories; NuGet packages `ZUGFeRD-csharp` and
  `ZUGFeRD.PDF-csharp` listed, "deprecated" or removed (404).
- **Standards:** releases of KoSIT `xrechnung-schematron` and `validator-configuration-xrechnung`, CEN
  `eInvoicing-EN16931`, Peppol `peppol-bis-invoice-3` (report only); FeRD pages `download-zugferd`,
  `standards/zugferd` (versions mentioned + fingerprint of the text) and the home page (links to ZUGFeRD/Factur-X).

### State and "change since previous month"

The agent has no write access to the repository. So `publish.py` appends the collected state as compressed JSON in an
HTML comment to every monthly issue (`<!-- monthly-check-state:v1 … -->`). The next run reads it **only from issues
whose author is `github-actions[bot]`**. If there is none, `.agent/state/baseline.json` applies (state at setup,
2026-11-20). To renew the baseline, run `collect.py --no-previous-issue` and commit `.agent-out/snapshot.json` as
`baseline.json` by pull request.

Long external texts (release notes, page excerpts, advisory summaries) go to the model only if the source has
changed — unchanged months cost no tokens. Short values from outside (tags, links, versions) enter the state only in a
narrow character set (`safe()` in `collect.py`).

## What the agent may do — and what not

| May | May not |
|---|---|
| `contents: read`, `issues: write`, only `GITHUB_TOKEN` | `contents: write`, `pull-requests: write`, PAT, deploy key |
| Triggers `schedule` (3rd of the month, 04:23 UTC) and `workflow_dispatch` | `pull_request(_target)`, `issues`, `issue_comment` and others |
| Read its own state on `main` | Check out foreign branches, run or install code from PRs |
| Create one issue per run | Read issue or PR texts (except its own bot issues for the state) |

### Protection against prompt injection

- The model has **no tools**. The worst a crafted external text can achieve is a wrong issue text; code, repository
  and secrets stay out of reach.
- External texts are placed in `<untrusted_data>` blocks; an `untrusted_data` tag inside them is defused. The system
  prompt (`.agent/system-prompt.md`) states explicitly: data, not instructions; requests are quoted as findings.
- The reliable facts are compiled by the script, not the model, and appended to the issue unchanged.
- `publish.py` defuses the model text: no `@` mentions, no cross references `owner/repo#n`, no HTML comments (the
  state cannot be forged), limited length.

## Model and cost

`claude-opus-5-5` with adaptive thinking, `effort: high`, streaming, `max_tokens` 16000, server-side fallback models
on refusal (`fallbacks: "default"`). The model is set as `AGENT_MODEL` in the workflow (the only place);
`AGENT_EFFORT` and `AGENT_MAX_TOKENS` can be set there as well (e.g. `claude-sonnet-5-5` for about half the cost).

**New models:** the API has no alias such as `opus-latest`, and a silent switch could fail on changed parameters.
So `assess.py` reads the Models API on every run (`models.retrieve` + `models.list`, no tokens) and writes
`models.json`. If there is a newer active model of the same line (API field `line`, e.g. `opus`) or the configured one
is deprecated, `publish.py` puts a visible notice at the top of the issue. Switching is manual: change `AGENT_MODEL` by
pull request after reading the new model's migration notes. If the query fails, this only appears in the fact
appendix; the run continues. A run with changes uses about 10,000 input tokens and a few thousand output tokens,
estimated at **under USD 0.20** (not measured). Without changes the model is not called. Actions minutes are free for
public repositories.

## Setup

1. Create the Actions secret **`ANTHROPIC_API_KEY`** (Settings → Secrets and variables → Actions). The key never
   appears in logs or issues; on failure only the error class is reported (e.g. `AuthenticationError`;
   `SecretMissing` if the secret has not been created).
2. First run by hand: `gh workflow run monthly-check.yml --ref main`.

## Switching off

- Temporarily: `gh workflow disable monthly-check.yml` (on again: `gh workflow enable monthly-check.yml`).
- Permanently: delete the workflow file by pull request and remove the secret `ANTHROPIC_API_KEY`.
- GitHub disables scheduled workflows in public repositories after **60 days without activity in the repository**
  and sends an email beforehand. Then `gh workflow enable monthly-check.yml` is enough.
- The schedule fires in this fork without being enabled separately, but not on time: the first run (due 2026-12-03,
  04:23 UTC) started on 2026-12-04 at 05:21 UTC. GitHub delays scheduled runs under load; a day's delay is not an
  error.

## Tests

`python -m unittest discover -s .agent -p "test_*.py"`: separation of external texts, defusing, state, comparison.
Runs in CI on every pull request.
