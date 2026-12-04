# AgentReview

An agentic code review assistant in .NET. It reads a pull request diff,
runs checks, and posts structured review comments with suggested fixes.

This is Day 1 of a day by day build. Right now the agent works from a
local sample diff and runs rule based checks only. The LLM reviewer
arrives on Day 3.

## Demo data

Everything here is demo data. The sample diff in `samples/sample-pr.diff`
is a made up change to an order service, written to show the three Day 1
rules: a TODO comment, a line over 120 characters, and an empty catch
block. No real code is reviewed yet.

## Run it

Prereqs: .NET 8 SDK.

```sh
cd src/AgentReview.Cli
dotnet run ../../samples/sample-pr.diff
```

Pass a different diff file path to review your own file in the same
simple format: a `File: <path>` line starts a file section, then
`<line number>: <added line>` lines list the added lines.

## How it works

The agent loop has four steps:

- Observe: parse the diff into files and added lines.
- Plan: decide which checks to run. Day 1 runs the rule based reviewer.
- Act: run the checks and collect structured comments. Each comment has
  a severity, file, line, rule, and suggestion.
- Reflect: write a short summary of what the agent did and why.

Reviewers plug in through the `IReviewer` interface, so the LLM reviewer
on Day 3 slots in without changing the loop.

## Config

`src/AgentReview.Cli/appsettings.json` holds the OpenAI model name only.
There are no API keys in the code or the config. The key comes from the
`OPENAI_API_KEY` environment variable only, and nothing reads it yet.

## Day by day plan

- Day 1: repo and solution scaffold, agent loop skeleton, rule based
  reviewer, config, README, CI workflow.
- Day 2: tools, read a real diff and PR files, run dotnet build and
  test parsers, more static checks.
- Day 3: LLM reviewer, OpenAI API call with rule based fallback,
  structured review comments.
- Day 4: output, post comments back to the PR or a local report, plus
  a small API and dashboard to browse reviews.
- Day 5: tests and CI green, demo PR reviewed against its own repo.
- Day 6: README polish, pin alongside TickPulse, CourtIQ and Easy
  Transit, add to the resume projects section.

## Build and test

```sh
dotnet build
dotnet test
```
