# VTT prompts

[AGENTS.md](../AGENTS.md) defines the workflow. These optional prompts work from the VTT root.

- Resume — “Continue the current handoff. Verify its baseline and run the next check.”
- Fix — “When [actor] does [action], I see [actual]. I expect [result]. Preserve [constraint]. Reproduce, fix and verify.”
- Visual change — “Match [reference] at [camera and moment]. Keep [accepted behavior]. Compare before and after from the same view.”
- Feature — “Implement [behavior] for [role]. Done means [observable check]. Leave [excluded cases] for later.”
- Review — “Review the diff against the relevant architecture standards. Rank concrete risks with file references, missing tests and smallest fixes. Read only.”
- Check-in — “Use $vtt-check-in and recommend one next step.”
- Pause — “Replace the active checkpoint with current evidence, corrections and the next check.”

Use [setup](CODEX_SETUP.md) for Editor commands and [harness](DEVELOPMENT_HARNESS.md) for iteration details.
