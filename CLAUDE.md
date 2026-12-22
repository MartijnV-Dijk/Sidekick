# Sidekick, with Exellion's features

A fork of [Sidekick](https://github.com/Sidekick-Poe/Sidekick) (MIT, C#, Avalonia windows hosting a Blazor UI) that adds the features of Exellion, the user's earlier Path of Exile 2 overlay: the Path of Building upgrade check, map run recording with waystones and loot, a second-monitor dashboard and price tags pinned on hovered items. The fork keeps merging Sidekick's updates, so Exellion code lives in its own projects and upstream files change as little as possible. The app keeps Sidekick's name. The user builds it vibe-coding style and tests every change in game; a friend still runs Exellion's released build until this fork does everything Exellion does.

Exellion's code is in `C:\Users\marti\GameDev\poe2-overlay`. Read its source when porting a feature; each port issue names the files.

Sidekick's own conventions are in `AGENTS.md` and apply here too.

## Layout

- `src/Sidekick.*`: Sidekick's projects, see `AGENTS.md`. Change them only through the seams listed below.
- `src/Sidekick.Modules.Exellion.*`: one project per Exellion feature, each with its own `StartupExtensions.cs`, pages and localization.
- `src/Sidekick.Modules.Exellion.NinjaPrices`: links the Path of Exile 2 items Sidekick's data leaves without a poe.ninja price, see the poe.ninja gotcha below.
- `src/Sidekick.Modules.Exellion.Overlay`: the Avalonia windows Exellion shows over the game (the loot toast and the price tags), so the feature projects stay free of Avalonia. Only the desktop app references it.
- `tests/Sidekick.Modules.Exellion.*.Tests`: their tests.
- `tests/Sidekick.Modules.Exellion.Testing`: helpers the Exellion test projects share (`ComponentTestContext`, `ManualTimeProvider`, `Query`, `ReadableText`, `TemporaryFolder`).
- `pob/`: headless Path of Building worker (`worker.lua`) and its setup script, copied unchanged from Exellion. Read `pob/README.md` before touching it.

## Upstream files this fork changes

Every upstream merge can conflict here and nowhere else. Keep each change to a line or two, and add a line to this list whenever another upstream file has to change.

- `LICENSE`: the fork's copyright line.
- `Sidekick.slnx`: the Exellion projects and their tests.
- `src/Sidekick.Web/ServerAppHost.cs`: one `AddSidekickExellion...()` call per Exellion module, after the upstream modules.
- `src/Sidekick.Web/Sidekick.Web.csproj`: a reference to each Exellion module no upstream project already references (map runs, dashboard, price tags, ninja prices).
- `src/Sidekick.Modules.Items/Sidekick.Modules.Items.csproj`: references to the upgrade check and map runs modules.
- `src/Sidekick.Modules.Items/ItemOverlay.razor`: the upgrade check tab and its result in the price check overlay, `<WaystoneCapture/>`, which remembers a price checked waystone for the next map run, `<TabletCapture/>`, which does the same for tablets, and `<MarkedModifiers/>` in the area tab, which lets the player mark waystone and tablet modifiers deadly, warning or good.
- `src/Sidekick.Common.Ui/Menu/SidekickSettingsMenu.razor`: the links to the upgrade check, map runs and price tags settings. Plain English text, since Sidekick's shared strings would need upstream translations.
- `src/Sidekick.Avalonia/App.axaml.cs`: the "Map run dashboard" tray item, which opens `/dashboard` in the default browser (plain English text, like the settings links), and the `AddSidekickExellionOverlay` call.
- `src/Sidekick.Avalonia/Sidekick.Avalonia.csproj`: a reference to the overlay project.
- `src/Sidekick.Apis.PoeNinja/Stash/NinjaStash.cs`, `Stash/Models/ApiStashLine.cs`, `Stash/Models/ApiStashOverview.cs`: read Path of Exile 2's stash prices from `primaryValue` and the overview's rates, since poe.ninja stopped sending `chaosValue`, `divineValue` and `exaltedValue` for Path of Exile 2 and every unique priced at 0.
- `src/Sidekick.Apis.PoeNinja/Stash/NinjaStashProvider.cs`: a normal, magic or rare tablet picks the precursor tablet entry of its rarity, which the base type filter never matched.
- `src/Sidekick.Common.Platform/Input/InputProvider.cs`: mouse side buttons (`Mouse4`, `Mouse5`, with modifiers) as hotkeys. `OnMousePressed` hands them to `OnKeybindPressed`, the keyboard path's second half split off, so they run hotkeys and record in the settings like keys. `OnMousePressed` is internal for `MouseButtonKeybindTests`.

## Rules of the game

GGG allows overlays that only read and display. Every Exellion feature keeps to this, with one exception below:

- One game action per key press: an Exellion hotkey sends exactly one Ctrl+C to the game, nothing more.
- Read the clipboard and `Client.txt`, nothing else from the game: no screen reading, no memory reading, no automatic hovering.
- The one exception to no screen reading, decided by the user: the hotkey that prices the expedition's Runeshape Combinations window (`Runeshapes/` in the price tags project), since the game copies nothing there. Each press takes one picture of the part of the focused game window where that window opens, and prices nothing unless its title is there. Pictures stay in memory, never saved or sent. It sends no key or click to the game and moves no mouse. GGG has not said it allows this, so don't claim it does, and don't widen it to another window or to capturing without a key press.
- poe.ninja about once an hour per overview, with an identifying User-Agent. Sidekick's poe.ninja client already caches each overview for an hour and sends `Sidekick`; reuse it rather than adding a second client.

Sidekick's own hotkeys that send more keys (chat commands, Find items, regex hotkeys, Ctrl+wheel stash tabs, the screenshot mouse wiggle) stay as upstream has them. The user decided this; don't turn them off or copy their pattern into Exellion features.

## Gotchas

- The Runeshape Combinations reader uses Windows' own text recognition through interfaces declared by hand in `WinRt.cs`, because a project that targets Windows can't be referenced by Sidekick's `net10.0` app. It needs a Windows language with text recognition installed and the game in English. `runeshape-combinations.png` in the price tags tests is a real window at 3440 x 1440; the tests that read it skip themselves where Windows can't recognize text. Crop any new example to the window itself, the repository is public.
- `gh` in a fork targets the parent repo by default. Always pass `--repo MartijnV-Dijk/Sidekick` to `gh pr create` and `gh issue`, or a PR lands on Sidekick-Poe.
- The updater (Velopack, `Sidekick.Modules.Updater/AutoUpdater.cs`) and `.github/workflows/release.yml` still point at Sidekick-Poe's releases. Repoint both before any release (issue #10), or installs update into upstream Sidekick.
- Same name, same data: settings and the database live in `%APPDATA%\sidekick`, shared with any real Sidekick install on the same PC.
- Exellion's run history is `%APPDATA%\exellion\apt-data\map-runs.ndjson`. The port reads and writes that same file in the same `MapRun` shape, so history keeps working and both apps can run side by side during the port. `MapRunStore` rereads what Exellion appended before every write, so a waystone or loot Exellion added survives. Serialization must stay byte-identical to Exellion's `JSON.stringify` (property order, relaxed escaping); `RecordingARealLogTests` checks this against a run Exellion's own recorder produced.
- Tablets are not part of Exellion's `MapRun`, and Exellion rebuilds a run from only the fields it knows, so it would wipe them. They live in `map-run-tablets.ndjson` next to the run history, keyed by run id, which only Sidekick writes. `MapRun.Tablets` is `[JsonIgnore]`; `MapRunStore` reads and writes that file.
- The game only reveals where Client.txt is while it runs (`IProcessProvider.ClientLogPath`, which lists every process, so `ClientLogFollower` asks every 15 seconds). The follower saves the last path in `Exellion_ClientLogPath` so an import works with the game closed. It starts at the end of the log, like Exellion; past runs come in only through Import on the map runs settings page.
- Sidekick prices from its data files: an item prices only when its item definition links to a poe.ninja entry. Upstream's data misses some (the whole Forgemarks overview, new uniques, all relics and unique tablets), so `NinjaLinkFiller` links them at startup by trade name and base type, with the entries the data lacks in `ninja-items.json`. `RealDataTests` fails when an upstream data update leaves a new entry unlinked. Sanguar Oil, Sanguar Resin, Sanguar Thread and the Runemastered Thunderstep have no item definition in the data yet, so they can't price until an upstream sync brings upstream's data of 19 December 2026; remove them from `RealDataTests` then.
- Warnings are errors (`Directory.Build.props`). Package versions live only in `Directory.Packages.props`.
- Every upstream `.resx` needs `fr` and `ko` translations, the localization generator checks it. Exellion projects set `<LocalizationCultures></LocalizationCultures>` in their `.csproj` and ship English only.
- Exellion settings use their own keys (`UpgradeCheckSettingKeys` and the like, prefixed `Exellion_`), never new entries in upstream `SettingKeys.cs`.
- Path of Building lives in `pob/` at the repo root; `PobDirectory` finds it by walking up from the running executable. Upgrade check tests that start the real worker skip themselves until `node pob/setup.mjs` has run.
- An installed Sidekick listens to the same hotkeys and takes port 5000, so the dev build moves to 5001 and both answer Ctrl+D. Exit the installed one from the tray before testing in game.
- bUnit's `Find` and `FindAll` fail to load with the AngleSharp version `Directory.Packages.props` pins for a security fix. Component tests use `Query` and `QueryAll` from `RenderedMarkup` instead.
- Blazor drops the whitespace between elements written on separate lines, so two inline spans render with no space between them. Space them with a margin or a flex gap.
- The UI build needs Node and npm on Windows.
- Closing the desktop window only hides it in the tray. Exit Sidekick from the tray before building, or the build fails on locked files.
- The working tree uses CRLF (`core.autocrlf`). Scripted text replacements must normalise `\r\n` first.

## Commands

```powershell
dotnet build Sidekick.slnx
dotnet test Sidekick.slnx
dotnet run --project src/Sidekick.Avalonia
node pob/setup.mjs
```

`node pob/setup.mjs` runs once per clone and after a PoB version bump, see `pob/README.md`.

## Taking upstream updates

```powershell
git fetch upstream
git switch -c upstream-sync main
git merge upstream/main
```

Resolve conflicts in the files listed above, build, run the tests, then open a PR like any other change.

## Workflow

1. Work from a GitHub issue (`gh issue list --repo MartijnV-Dijk/Sidekick`), one issue per branch named `feature/<issue#>`.
2. Write tests with the change: xUnit and Moq like upstream, and bUnit for Blazor components, one test file per component.
3. Before committing, build the solution and run the tests, all green.
4. Push the branch, open a PR on the fork ending in `Closes #<issue#>`, and tell the user what to try in game. Merge after the user confirms it works.

## Releasing

Release only when the user asks, and only after issue #10 repointed the updater to this fork.
