# Roadmap

The goal is to make the hospital easier to understand, not to simplify the simulation. Versions below are planning targets, not release commitments. We'll adjust them when the game's limitations become clear.

| Milestone | Scope |
| --- | --- |
| v0.1 - Foundation | Native loader, reproducible build, basic UI hook, sandbox checks and game architecture notes. |
| v0.2 - Patient and procedure inspector | Show why a patient is waiting and what a procedure (especially surgery) needs before it can begin. |
| v0.3 - Patient journey | Explain admissions, location changes, transfers, care stages and discharge delays. |
| v0.4 - Rooms and construction | Clear missing-equipment and access warnings, room requirements, searchable construction tools where practical. |
| v0.5 - Staffing and hospital operations | Staff availability and assignment visibility, queues, beds, demand and operational bottlenecks. |
| v0.6 - Alerts and usability | Notification filtering/aggregation, easier navigation, remembered preferences and contextual help. |
| v0.9 - Compatibility and accessibility | UI scaling, readability, localization, optional features, vanilla/DLC/mod tests, performance and release preparation. |
| v1.0 - Public release | A documented, tested release with installation, removal, known limitations and Workshop packaging if supported. |

## What counts as done?

Each milestone should have a working feature (or documented research result for foundation work), a short explanation of how it works, and repeatable verification steps. Confirm observed game states rather than guess; label inferred explanations and show when information is unavailable. Keep all current gameplay behavior intact unless a specific optional bug fix is agreed on.

No changes to medical content, AI decision-making, finances or patient generation are planned for the initial overhaul. Major redesigns, multi-action undo, and other difficult changes remain exploratory until we know what the game exposes.

See [GitHub issues](https://github.com/JaysPancake/Clarity/issues) for individual tasks and [milestones](https://github.com/JaysPancake/Clarity/milestones) for progress.
