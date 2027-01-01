# Working on Clarity

Start with the active milestone in [ROADMAP.md](ROADMAP.md). Use [CONTRIBUTING.md](CONTRIBUTING.md) for setup and [UI-modding.md](UI-modding.md) for game hooks.

- Keep changes focused on a player question. Preserve simulation rules, hidden information and existing controls. Ask before changing gameplay, adding required dependencies or expanding release scope.
- Match the existing C# style. Keep the native loader, net35 and Harmony 2.2.2 unless a replacement has been tested in game.
- Verify game methods locally. Separate facts from estimates and handle missing data. Keep advice optional.
- Avoid repeated scans, duplicate controls and log spam. Check panel changes, localization and UI scaling.
- If a module fails, leave the original interface usable. The prototype watcher deliberately creates the test badge when the Harmony hook fails.
- Keep local paths, decompiled sources, game assets, assemblies and build output out of Git. Leave original game files untouched.
- Update the relevant guide when setup or behavior changes. Record what you tested and what remains unverified. Distinguish a successful build from an in-game test.
