# Working on Clarity

Clarity is a Project Hospital UI and quality-of-life mod. Read [readme.md](readme.md), [CONTRIBUTING.md](CONTRIBUTING.md), [ROADMAP.md](ROADMAP.md) and [UI-modding.md](UI-modding.md) before changing game-facing code.

- Follow the current milestone and keep changes focused. Ask before changing simulation rules, adding a required dependency, or changing release scope.
- Match the existing C# style and native `HospitalMod` loader. Keep `net35` and Harmony 2.2.2 unless a compatibility change is justified and tested.
- Inspect locally available game references before relying on undocumented methods. Do not invent game APIs or claim an inferred reason is confirmed. Handle unavailable data gracefully.
- Keep game assemblies, decompiled code, original assets, local paths and build output out of Git. Never edit the original game files.
- Make UI additions idempotent; preserve the original controls, selections, game visibility rules and localization. Keep patches small and safe on menu/scene changes. Avoid per-frame scans or repeated log spam.
- Prefer disabled/vanilla fallback behavior if a patch cannot be applied. Test with and without relevant features enabled. Do not claim a build or runtime test passed unless it was run.
- Update the relevant existing documentation when a feature or build step changes. Record new hook names, known limitations and how to reproduce a test. Keep documentation concise and readable for volunteer modders.
- Use clear commit messages and issue references. Do not fabricate authorship, contributors, reviews, or test results. Keep any assistance disclosure accurate if requested.

Build and smoke-test instructions are in [CONTRIBUTING.md](CONTRIBUTING.md). If the game isn't available in the current environment, state what remains to be tested.
