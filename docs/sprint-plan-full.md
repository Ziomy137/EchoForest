# Sprint Plan — EchoForest Full Game

## Post-Demo Development Plan

**Document Version:** 1.0  
**Last Updated:** April 23, 2026  
**Baseline:** Demo complete (Sprint 0–4, 106 story points, 794 passing tests, 99.81% coverage)  
**Target:** Full playable game — all areas, all systems, complete narrative  
**Methodology:** Test-Driven Development (TDD) — tests written before implementation  
**Platform:** Windows / Linux / macOS (Godot + C#)  
**Sprint Length:** 2 weeks  
**Total Estimated Duration:** ~26 weeks after the demo (13 sprints, 6 phases)

---

## What the Demo Delivered

| System                      | Status      | Notes                                     |
| --------------------------- | ----------- | ----------------------------------------- |
| Project foundation & CI/CD  | ✅ Complete | GitHub Actions, 90% coverage gate         |
| Isometric TileMap + Z-sort  | ✅ Complete | 64×32 px tiles, depth ordering works      |
| Camera follow + bounds      | ✅ Complete | Smooth lerp, pixel snap                   |
| Color palette + shader      | ✅ Complete | 16 palette colors, PaletteValidator       |
| Generic state machine       | ✅ Complete | PlayerStateMachine with valid transitions |
| Player movement (4-dir)     | ✅ Complete | Walk/run, diagonal normalization          |
| Player animation controller | ✅ Complete | 12 animation clips, no-restart logic      |
| Collision & physics         | ✅ Complete | CharacterBody2D, layer constants          |
| Cottage exterior scene      | ✅ Complete | 30×20 tile grid, all props placed         |
| Scene loader & bootstrap    | ✅ Complete | Async-capable, spawn point integration    |
| Minimal demo HUD            | ✅ Complete | Build label, tutorial hint, debug state   |
| Platform export (all 3 OS)  | ✅ Complete | CI exports Windows / Linux / macOS        |

---

## Full Game Definition of Done

The game is considered shippable when:

- [ ] All 6 game areas are fully playable and connected
- [ ] Complete main quest chain (5 quests) is implementable and finishable
- [ ] Player can reach the end credits from a fresh start
- [ ] NPC dialogue is implemented for Wife, Local Mage, and key city NPCs
- [ ] Combat system functional (sword melee + bow ranged)
- [ ] Inventory and equipment system fully working with visual updates
- [ ] Save/Load system persists all critical game state
- [ ] Main Menu with all screens (New Game, Load, Settings, Credits, Exit)
- [ ] Audio: background music per area + key SFX implemented
- [ ] Day/night color cycle functional
- [ ] All C# game logic maintains ≥ 90% unit test coverage
- [ ] CI pipeline green on `main` at all times
- [ ] Stable 60 FPS across all areas on target hardware
- [ ] No critical runtime errors or unhandled exceptions

---

## TDD Workflow — Unchanged

```
1. RED   → Write a failing unit test for the expected behavior
2. GREEN → Write the minimum code to make the test pass
3. REFACTOR → Clean code without breaking tests
4. COMMIT → Commit test + implementation together
```

Coverage gate: PRs blocked if coverage drops below 90%.

---

## Phase 1 — Menus, Settings & Persistence

> **Goal:** Player can start, save, load and quit the game through a fully functional Main Menu.
> These are prerequisite systems for everything else — without save/load no other system can
> persist between sessions.

---

## Sprint 5 — Main Menu, Settings & Save/Load System

**Duration:** 2 weeks | **Dates:** Week 11–12  
**Goal:** Full Main Menu with all screens functional, game settings persisted to disk, save/load game state

---

### S5-01 — Main Menu Scene

**Status: ✅ COMPLETED**

**Type:** UI  
**Assignee:** Developer  
**Estimate:** 5 points

**Tasks:**

- [x] Create `MainMenu.tscn` with `CanvasLayer` root
- [x] Implement all 6 buttons from UI/UX spec using palette colors:
  - **New Game** → transitions to game bootstrap (new playthrough)
  - **Continue** → loads most recent save file (grayed out if none exists)
  - **Load Game** → opens `LoadGameScreen.tscn`
  - **Settings** → opens `SettingsScreen.tscn`
  - **Credits** → opens `CreditsScreen.tscn`
  - **Exit** → calls `get_tree().quit()`
- [x] Create `MainMenuController.cs` implementing `IMainMenuController`:
  - `OnNewGame()`, `OnContinue()`, `OnLoadGame()`, `OnSettings()`, `OnCredits()`, `OnExit()`
  - `IsContinueEnabled → bool` (true when save file exists)
- [x] Create `MainMenuConfig.cs` with scene path constants
- [x] Create `ISaveService`, `IApplicationController`, `IMainMenuController` interfaces
- [x] Create `MockSaveService`, `MockApplicationController`, `MockSceneLoader` test doubles
- [x] Create `NullSaveService` (placeholder until S5-04 save system)
- [x] Create `GodotApplicationController` (Godot quit wrapper, excluded from coverage)
- [x] Create `MainMenuNode.cs` Godot `CanvasLayer` wrapper (excluded from coverage)
- [x] Background: static image — cottage exterior scene as panoramic (placeholder — Deep Black #1a1a1a ColorRect)
- [x] Button hover, press, disabled visual states (StyleBoxFlat per palette; Gold #ffd700 highlight on hover/press)
- [x] Main menu background music placeholder (`AudioStreamPlayer` node — no stream, wired to Master bus)

**Acceptance Criteria:**

- All 6 buttons navigate to correct screens or perform correct action
- "Continue" is disabled when no save file exists
- "Continue" loads last session correctly when save exists
- Palette colors used for all UI elements

**Tests Required:**

```csharp
// MainMenuControllerTest.cs
[Test] public void MainMenu_ContinueButton_DisabledWhenNoSaveFile() {
    var saveSvc = new MockSaveService(hasSave: false);
    var ctrl = new MainMenuController(saveSvc);
    Assert.IsFalse(ctrl.IsContinueEnabled);
}
[Test] public void MainMenu_ContinueButton_EnabledWhenSaveExists() {
    var saveSvc = new MockSaveService(hasSave: true);
    var ctrl = new MainMenuController(saveSvc);
    Assert.IsTrue(ctrl.IsContinueEnabled);
}
[Test] public void MainMenu_OnNewGame_RequestsSceneLoad() {
    var sceneLoader = new MockSceneLoader();
    var ctrl = new MainMenuController(new MockSaveService(), sceneLoader);
    ctrl.OnNewGame();
    Assert.IsTrue(sceneLoader.WasLoadRequested);
}
[Test] public void MainMenu_OnExit_CallsQuit() {
    var appCtrl = new MockApplicationController();
    var ctrl = new MainMenuController(new MockSaveService(), appCtrl: appCtrl);
    ctrl.OnExit();
    Assert.IsTrue(appCtrl.QuitWasCalled);
}
```

---

### S5-02 — Settings Screen

**Status: ✅ COMPLETED**

**Type:** UI / Engine  
**Assignee:** Developer  
**Estimate:** 8 points

**Tasks:**

- [x] Create `SettingsScreen.tscn` with all options from TDD §3.4:
  - **Window Mode:** Windowed / Borderless Fullscreen (default: Windowed)
  - **Monitor:** dropdown (visible only in Borderless Fullscreen mode)
  - **FPS Limit:** 30 / 60 / 120 / 144 / Unlimited (grayed out when VSync active)
  - **VSync:** toggle (when enabled, FPS Limit is grayed out)
  - **Brightness:** slider 0–200% (default 100%)
  - **Gamma:** slider 0–200% (default 100%)
- [x] Create `WindowMode.cs` enum (`Windowed`, `BorderlessFullscreen`)
- [x] Create `IDisplayServer` + `ISettingsController` interfaces
- [x] Create `SettingsController.cs` implementing `ISettingsController`:
  - `SetWindowMode`, `SetVSync`, `SetFpsLimit`, `SetMonitor`, `SetBrightness`, `SetGamma`
  - `IsFpsLimitEnabled` — false when VSync on
  - `IsMonitorDropdownVisible` — true when Borderless Fullscreen
  - `Apply()` commits pending changes via `IDisplayServer`
  - `Cancel()` reverts to last committed snapshot
- [x] Create `MockDisplayServer` test double
- [x] Create `GodotDisplayServer` Godot wrapper (excluded from coverage)
- [x] Create `SettingsScreenNode.cs` Godot CanvasLayer wrapper (excluded from coverage)
- [x] "Apply" button applies all pending changes; "Cancel" reverts to saved values
- [x] "Back" button returns to Main Menu
- [x] Brightness/Gamma sliders apply post-process in real-time via `GodotDisplayServer`

**Acceptance Criteria:**

- Window mode change applies instantly without restart
- Monitor dropdown only visible in Borderless Fullscreen mode
- FPS Limit control grayed out when VSync is active
- Brightness/Gamma sliders apply visually in real-time
- Pressing "Cancel" reverts uncommitted changes

**Tests Required:**

```csharp
// SettingsControllerTest.cs
[Test] public void Settings_VSync_Enabled_FpsLimitIsDisabled() {
    var ctrl = new SettingsController(new MockDisplayServer());
    ctrl.SetVSync(true);
    Assert.IsFalse(ctrl.IsFpsLimitEnabled);
}
[Test] public void Settings_VSync_Disabled_FpsLimitIsEnabled() {
    var ctrl = new SettingsController(new MockDisplayServer());
    ctrl.SetVSync(false);
    Assert.IsTrue(ctrl.IsFpsLimitEnabled);
}
[Test] public void Settings_WindowMode_Borderless_ShowsMonitorDropdown() {
    var ctrl = new SettingsController(new MockDisplayServer());
    ctrl.SetWindowMode(WindowMode.BorderlessFullscreen);
    Assert.IsTrue(ctrl.IsMonitorDropdownVisible);
}
[Test] public void Settings_WindowMode_Windowed_HidesMonitorDropdown() {
    var ctrl = new SettingsController(new MockDisplayServer());
    ctrl.SetWindowMode(WindowMode.Windowed);
    Assert.IsFalse(ctrl.IsMonitorDropdownVisible);
}
[Test] public void Settings_Brightness_OutOfRange_ClampedTo0To200() {
    var ctrl = new SettingsController(new MockDisplayServer());
    ctrl.SetBrightness(250f);
    Assert.AreEqual(200f, ctrl.Brightness);
    ctrl.SetBrightness(-10f);
    Assert.AreEqual(0f, ctrl.Brightness);
}
[Test] public void Settings_Cancel_RevertsUncommittedChanges() {
    var ctrl = new SettingsController(new MockDisplayServer());
    ctrl.SetBrightness(50f);
    ctrl.Cancel();
    Assert.AreEqual(100f, ctrl.Brightness); // default
}
```

---

### S5-03 — User Config Persistence

**Status: ✅ COMPLETED**

**Type:** System  
**Assignee:** Developer  
**Estimate:** 3 points

**Tasks:**

- [x] Create `UserConfig.cs` — plain data class holding all settings:
  - `WindowMode`, `MonitorIndex`, `FpsLimit`, `VSync`, `Brightness`, `Gamma`
- [x] Create `ConfigService.cs` implementing `IConfigService`:
  - `Save(UserConfig config)` — serializes to JSON at `user://settings.json`
  - `Load() → UserConfig` — deserializes from disk; returns defaults if file absent
  - `GetDefaults() → UserConfig` — returns factory defaults
- [x] Load config on game start; apply before first frame renders
- [x] Settings screen calls `ConfigService.Save()` on "Apply"

**Acceptance Criteria:**

- Settings persist across game restarts
- Missing/corrupt config file falls back to defaults gracefully
- No personally identifiable information written to config

**Tests Required:**

```csharp
// ConfigServiceTest.cs
[Test] public void ConfigService_SaveAndLoad_RoundTrip() {
    var svc = new ConfigService(new MockFileSystem());
    var config = new UserConfig { Brightness = 120f, VSync = true };
    svc.Save(config);
    var loaded = svc.Load();
    Assert.AreEqual(120f, loaded.Brightness);
    Assert.IsTrue(loaded.VSync);
}
[Test] public void ConfigService_MissingFile_ReturnsDefaults() {
    var svc = new ConfigService(new MockFileSystem(fileExists: false));
    var config = svc.Load();
    Assert.AreEqual(100f, config.Brightness);
    Assert.AreEqual(100f, config.Gamma);
}
[Test] public void ConfigService_CorruptFile_ReturnsDefaults() {
    var fs = new MockFileSystem(content: "not valid json{{{{");
    var svc = new ConfigService(fs);
    var config = svc.Load();
    Assert.IsNotNull(config);
}
```

---

### S5-04 — Save/Load Game System

**Type:** System  
**Assignee:** Developer  
**Estimate:** 8 points  
**Status: ✅ COMPLETED** (save triggers at area transitions deferred to gameplay sprint)

**Tasks:**

- [x] Define `SaveData.cs` — serializable data class containing:
  - `PlayerPosition` (Vector2 as float pair)
  - `CurrentArea` (enum or string scene path)
  - `QuestStates` (dictionary: quest ID → `QuestState` enum)
  - `InventoryItems` (list of item IDs + quantities)
  - `EquippedItems` (equipment slot → item ID)
  - `PlayerHealth` (float)
  - `SaveTimestamp` (DateTime, UTC)
  - `PlaytimeTotalSeconds` (double)
- [x] Create `SaveService.cs` implementing `ISaveDataService` (extends `ISaveService`):
  - `Save(SaveData data, int slot)` — writes to `user://save_slot_{slot}.json`
  - `Load(int slot) → SaveData` — reads from disk
  - `Delete(int slot)` — removes save file
  - `GetSaveSlots() → List<SaveSlotInfo>` — returns metadata for all slots
  - `HasSave(int slot) → bool`
  - `HasSaveFile() → bool` — scans slots 1–5; satisfies `ISaveService` compat for Continue button
- [x] Create `LoadGameScreen.tscn` — displays 5 save slots with area, playtime, date; Load buttons disabled for empty slots
- [x] `QuestState` enum, `SaveSlotInfo` metadata record, `SaveDataException` custom exception
- [x] `IFileSystem.Delete()` added; `MainMenuNode` wired to real `SaveService`

**Acceptance Criteria:**

- Save and load preserves player position, quest state, inventory
- Loading a save file puts player in the correct area at the correct position
- Corrupt or missing save slot is handled gracefully (no crash)
- Playtime accumulates correctly across sessions

**Tests Required:**

```csharp
// SaveServiceTest.cs
[Test] public void SaveService_SaveAndLoad_PreservesPlayerPosition() {
    var svc = new SaveService(new MockFileSystem());
    var data = new SaveData { PlayerPosition = new Vector2(320f, 240f) };
    svc.Save(data, slot: 1);
    var loaded = svc.Load(1);
    Assert.AreEqual(320f, loaded.PlayerPosition.X, 0.001f);
    Assert.AreEqual(240f, loaded.PlayerPosition.Y, 0.001f);
}
[Test] public void SaveService_SaveAndLoad_PreservesQuestState() {
    var svc = new SaveService(new MockFileSystem());
    var data = new SaveData();
    data.QuestStates["q_kidnapped"] = QuestState.Completed;
    svc.Save(data, slot: 1);
    var loaded = svc.Load(1);
    Assert.AreEqual(QuestState.Completed, loaded.QuestStates["q_kidnapped"]);
}
[Test] public void SaveService_HasSave_FalseForEmptySlot() {
    var svc = new SaveService(new MockFileSystem(fileExists: false));
    Assert.IsFalse(svc.HasSave(1));
}
[Test] public void SaveService_Delete_RemovesFile() {
    var fs = new MockFileSystem();
    var svc = new SaveService(fs);
    svc.Save(new SaveData(), slot: 1);
    svc.Delete(1);
    Assert.IsFalse(svc.HasSave(1));
}
[Test] public void SaveService_CorruptFile_ThrowsSaveDataException() {
    var fs = new MockFileSystem(content: "{{corrupted}}");
    var svc = new SaveService(fs);
    Assert.Throws<SaveDataException>(() => svc.Load(1));
}
```

---

### S5-05 — Credits Screen

**Type:** UI  
**Assignee:** Developer  
**Estimate:** 2 points  
**Status: ✅ COMPLETED**

**Tasks:**

- [x] Create `CreditsScreen.tscn` — scrolling credits using `RichTextLabel`
- [x] Credit sections: Studio name, Lead Developer, Developer(s), Artist, Level Designer, QA, Tools used (Godot, NUnit, GUT, GitHub Actions)
- [x] Auto-scrolls via Tween; "Back" button returns to main menu at any point
- [x] Uses palette-compliant colors
- [x] `ICreditsController` interface + `CreditsController` pure-C# class
- [x] `CreditsScreenNode.cs` Godot CanvasLayer wrapper (`[ExcludeFromCodeCoverage]`)

**Acceptance Criteria:**

- Credits scroll at a readable pace
- "Back" works at any point in the scroll
- All team roles are credited

**Tests Required:**

```csharp
// CreditsControllerTest.cs
[Test] public void Credits_OnBack_NavigatesTo_MainMenu() {
    var nav = new MockNavigationService();
    var ctrl = new CreditsController(nav);
    ctrl.OnBack();
    Assert.AreEqual("MainMenu", nav.LastRequestedScreen);
}
```

---

**Sprint 5 Summary:**

| Story                     | Points | Owner     |
| ------------------------- | ------ | --------- |
| S5-01 Main Menu ✅        | 5      | Developer |
| S5-02 Settings Screen ✅  | 8      | Developer |
| S5-03 Config Persistence  | 3      | Developer |
| S5-04 Save/Load System ✅ | 8      | Developer |
| S5-05 Credits Screen ✅   | 2      | Developer |
| **Total**                 | **26** |           |

---

## Sprint 6 — Full HUD, Dialogue System & NPC Framework

**Duration:** 2 weeks | **Dates:** Week 13–14  
**Goal:** Complete in-game HUD, NPC interaction system, and dialogue trees functional.
These are prerequisites for all quest and story content.

---

### S6-01 — Full Game HUD

**Type:** UI  
**Assignee:** Developer  
**Estimate:** 8 points  
**Status: ✅ COMPLETED** (damage flash → S7-01; quest fade-in → S7-03; pause toggle → S6-02)

**Tasks:**

- [x] Create `GameHUD.tscn` containing all elements from UI/UX spec §4:
  - **Health Bar** (top-left): `ProgressBar` fill + numerical `X/Y` label
  - **Equipment Display** (top-right): `WeaponLabel` placeholder
  - **Quest Objective** (top-left, below health): quest name, objective text, progress `1/3`
  - **Minimap** (bottom-right): `ColorRect` placeholder labelled "Map"
  - **Interaction Prompt** (bottom-center): `[E] {action}` label, hidden by default
- [x] Create `IGameHudController` + `GameHudController.cs`:
  - `UpdateHealth(float current, float max)` — clamps ratio to [0,1]
  - `SetActiveWeapon(string? weaponId)` — stores weapon ID for equipment display
  - `SetQuestObjective(string questName, string objectiveText, int current, int total)`
  - `ShowInteractionPrompt(string action)` / `HideInteractionPrompt()`
  - `UpdateMinimap(float playerX, float playerY, string areaId)`
- [x] `GameHudNode.cs` — Godot CanvasLayer wrapper (`[ExcludeFromCodeCoverage]`)
- [ ] Health bar damage flash (Tween) → **moved to S7-01** (subscribe to `PlayerHealthChangedEvent`)
- [ ] Quest objective fade-in Tween → **moved to S7-03** (driven by quest events)
- [ ] Pause menu toggle via `pause` input action → **moved to S6-02**

**Acceptance Criteria:**

- Health bar visually fills/depletes proportionally
- Quest objective always shows current active objective
- Interaction prompt appears only when player is in range of an interactable
- Equipment slots update within 1 frame of equipment change

**Tests Required:**

```csharp
// GameHudControllerTest.cs
[Test] public void HUD_HealthBar_ReflectsCurrentHealth() {
    var ctrl = new GameHudController();
    ctrl.UpdateHealth(50f, 100f);
    Assert.AreEqual(0.5f, ctrl.HealthFillRatio, 0.001f);
}
[Test] public void HUD_HealthBar_ClampedBetween0And1() {
    var ctrl = new GameHudController();
    ctrl.UpdateHealth(150f, 100f);
    Assert.LessOrEqual(ctrl.HealthFillRatio, 1f);
    ctrl.UpdateHealth(-10f, 100f);
    Assert.GreaterOrEqual(ctrl.HealthFillRatio, 0f);
}
[Test] public void HUD_InteractionPrompt_Visible_WhenShown() {
    var ctrl = new GameHudController();
    ctrl.ShowInteractionPrompt("Talk");
    Assert.IsTrue(ctrl.IsInteractionPromptVisible);
}
[Test] public void HUD_InteractionPrompt_Hidden_WhenHidden() {
    var ctrl = new GameHudController();
    ctrl.ShowInteractionPrompt("Talk");
    ctrl.HideInteractionPrompt();
    Assert.IsFalse(ctrl.IsInteractionPromptVisible);
}
[Test] public void HUD_QuestObjective_UpdatesText() {
    var ctrl = new GameHudController();
    ctrl.SetQuestObjective("Kidnapped", "Wake up", 1, 3);
    Assert.AreEqual("Kidnapped", ctrl.CurrentQuestName);
    Assert.AreEqual("Wake up", ctrl.CurrentObjectiveText);
    Assert.AreEqual("1/3", ctrl.ObjectiveProgress);
}
```

---

### S6-02 — Pause Menu

**Type:** UI  
**Assignee:** Developer  
**Estimate:** 3 points  
**Status: ✅ COMPLETED**

**Tasks:**

- [x] Create `PauseMenu.tscn` — overlay on `CanvasLayer` (highest Z-order)
- [x] Pause menu options: **Resume**, **Settings**, **Save Game**, **Return to Main Menu**
- [x] Toggle on `pause` input action; open `PauseMenu` overlay and disable Player processing (avoids `get_tree().paused` GUI-input limitation in Godot 4)
- [x] Wire `CottageAreaNode` to detect `pause` input action and show `PauseMenu` overlay
- [x] Create `PauseMenuController.cs`:
  - `OnResume()` — unpauses
  - `OnSettings()` — opens Settings screen (shared with main menu)
  - `OnSaveGame()` — triggers save + sets `GameSaved` flag
  - `OnMainMenu()` — returns to main menu

**Acceptance Criteria:**

- Game world freezes while pause menu is visible
- Settings opened from pause menu returns back to pause menu (not main menu)
- "Return to Main Menu" shows confirmation dialog if unsaved progress exists

**Tests Required:**

```csharp
// PauseMenuControllerTest.cs
[Test] public void PauseMenu_OnResume_UnpausesGame() {
    var gameState = new MockGameState();
    var ctrl = new PauseMenuController(gameState);
    ctrl.Open();
    ctrl.OnResume();
    Assert.IsFalse(gameState.IsPaused);
}
[Test] public void PauseMenu_OnSave_TriggersSave() {
    var saveService = new MockSaveService();
    var ctrl = new PauseMenuController(saveService: saveService);
    ctrl.OnSaveGame();
    Assert.IsTrue(saveService.SaveWasCalled);
}
```

**Test Suite Breakdown:**

| Test File                         | Tests | Sprint | Notes                                                                                                       |
| --------------------------------- | ----- | ------ | ----------------------------------------------------------------------------------------------------------- |
| `PauseMenuControllerTest.cs`      | 12    | S6-02  | Pause menu controller coverage; CI fix.                                                                     |
| `InteractionDetectorTest.cs`      | 9     | S6-03  | NPC range, nearest-target, HUD, and interaction coverage.                                                   |
| `NpcControllerTest.cs`            | 4     | S6-03  | NPC interaction contract and validation coverage.                                                           |
| `DialogueServiceTest.cs`          | 7     | S6-04  | JSON dialogue loading, links, and malformed-data coverage.                                                  |
| `DialogueControllerTest.cs`       | 6     | S6-04  | Conversation lifecycle, named-line start, events, and auto-save coverage.                                   |
| `EventBusTest.cs`                 | 7     | S7-01  | Typed delivery, unsubscribe, clear, and safe handler mutation.                                              |
| `QuestServiceTest.cs`             | 10    | S7-02  | Quest states, objective events, chaining, and save restoration.                                             |
| `QuestDatabaseTest.cs`            | 2     | S7-02  | Loading multiple JSON quest definitions by ID.                                                              |
| `QuestJournalControllerTest.cs`   | 5     | S7-03  | Event-driven quest sections, checkboxes, and cleanup coverage.                                              |
| `CutsceneSequencerTest.cs`        | 10    | S7-04  | Sequencing, empty/async input block, lifecycle events, and step adapters.                                   |
| `AreaTransitionServiceTest.cs`    | 6     | S8-01  | Transition event, save order/snapshot, target scene, named spawn, and quest-state coverage.                 |
| `FarmSceneConfigTest.cs`          | 9     | S8-02  | Farm grid, terrain zones, source IDs, prop collisions, and asset metadata coverage.                         |
| `ForestPathSceneConfigTest.cs`    | 14    | S8-03  | Forest grid, continuous path, stream crossing, colliders, props, markers, and asset metadata coverage.      |
| `CityArtPackTest.cs`              | 5     | S9-01  | City asset registration, dimensions, palette metadata, and architecture scale coverage.                     |
| `CitySceneConfigTest.cs`          | 10    | S9-02  | City grid, streets, building footprints, market, NPC anchors, and navigability coverage.                    |
| `MagesTowerSceneConfigTest`       | 11    | S9-03  | Tower rooms, door round-trip, navigable routes, props, Mage anchor, and terrain coverage.                   |
| `PortalChamberSceneConfigTest.cs` | 9     | S10-01 | Chamber layout, portal positions, pillar/cage collision, route reachability, terrain, and Tower return.     |
| `WorldNavigationTest.cs`          | 5     | S10-02 | Forward/reverse traversal, all transition events, save state, default markers, and target spawn IDs.        |
| `MinimapControllerTest.cs`        | 7     | S10-03 | World-to-map transform, clamping, area event/map selection, asset presence, visibility toggle, and cleanup. |
| `ItemDatabaseTest.cs`             | 27    | S11-01 | Item catalog loading, enum parsing, validation, duplicate IDs, icon assets, and runtime item instances.     |
| `InventoryManagerTest.cs`         | 22    | S11-02 | Slot limits, stacking, atomic mutations, quantity validation, overflow protection, and change events.       |
| `EquipmentManagerTest.cs`         | 15    | S11-03 | Slot/type matching, replacement/unequip, inventory exchange, invalid IDs, and equipment events.             |
| `PlayerHealthManagerTest.cs`      | 10    | S11-03 | Damage/healing clamps, health events, one-time death event, and input validation.                           |
| `InteriorVisibilityControllerTest.cs` | 12 | S11A-03 | Interior enter/exit hysteresis, wall cutaway, adjacent-region ownership, and spawn initialization. |
| `S11A04VisualRegressionTest.cs` | 5 | S11A-04 | Six-area before/after presence, 1280×720 parity, and sprint evidence assertions. |
| `DimensionalWorldObjectLayoutTest.cs` | 10 | S11A-02 | Dimensional classifications, authored buildings, blocking bases, ground-plane exclusions, and registry coverage. |
| `InventoryItemUseServiceTest.cs`  | 5     | S11-03 | Tincture consumption/healing, max-health cap, invalid uses, and event unsubscribe.                          |
| `GameplayStatePersistenceTest.cs` | 6     | S11-03 | Inventory/equipment/health snapshots, transition/pause save, save/load restore, and new-game reset.         |

---

### S6-03 — NPC Framework & Interaction System

**Type:** Gameplay / System  
**Assignee:** Lead Developer  
**Estimate:** 8 points
**Status: ✅ COMPLETED**

**Tasks:**

- [x] Create `INpc` interface:
  - `NpcId` (string)
  - `DisplayName` (string)
  - `InteractionRadius` (float)
  - `Interact(IPlayerController player)`
  - `IsInteractable → bool`
- [x] Create `NpcController.cs` pure-C# interaction controller with `NpcControllerNode.cs` `CharacterBody2D` wrapper
- [x] Create `InteractionDetector.cs` with `InteractionDetectorNode.cs` `Area2D` player child; detects when player enters NPC interaction radius
  - Raises `InteractableEntered(INpc npc)` and `InteractableExited(INpc npc)` events
  - Calls `GameHudController.ShowInteractionPrompt("Talk")` on enter
  - On `interact` input action: calls `npc.Interact(player)`
- [x] NPCs have an `Idle` animation loop (temporary existing idle sprites pending S16-01 NPC art)
- [x] NPCs face toward player when interaction starts
- [x] Add Wife NPC placeholder to Cottage scene (non-functional dialogue for now)

**Acceptance Criteria:**

- Interaction prompt shows when player enters NPC radius
- Prompt hides when player leaves radius
- Pressing `interact` while in range calls `Interact()` on the NPC
- Only nearest NPC is targeted when multiple are in range

**Tests Required:**

```csharp
// InteractionDetectorTest.cs
[Test] public void Detector_WithinRadius_RaisesEnteredEvent() {
    bool raised = false;
    var detector = new InteractionDetector(new GameHudController());
    detector.InteractableEntered += _ => raised = true;
    var mockNpc = new MockNpc { InteractionRadius = 100f };
    detector.TrackNpc(mockNpc, distance: 50f);
    Assert.IsTrue(raised);
}
[Test] public void Detector_OutsideRadius_DoesNotRaiseEvent() {
    bool raised = false;
    var detector = new InteractionDetector(new GameHudController());
    detector.InteractableEntered += _ => raised = true;
    var mockNpc = new MockNpc { InteractionRadius = 50f };
    detector.TrackNpc(mockNpc, distance: 100f);
    Assert.IsFalse(raised);
}
[Test] public void Detector_MultipleNpcs_TargetsNearest() {
    var detector = new InteractionDetector(new GameHudController());
    var npc1 = new MockNpc { NpcId = "wife", InteractionRadius = 100f };
    var npc2 = new MockNpc { NpcId = "mage", InteractionRadius = 100f };
    detector.TrackNpc(npc1, distance: 80f);
    detector.TrackNpc(npc2, distance: 40f);
    Assert.AreEqual("mage", detector.NearestInteractable.NpcId);
}
```

---

### S6-04 — Dialogue System

**Type:** Gameplay / System  
**Assignee:** Developer  
**Estimate:** 8 points
**Status: ✅ COMPLETED**

**Tasks:**

- [x] Define dialogue data format in JSON:
  ```json
  {
    "npc_id": "wife",
    "lines": [
      {
        "id": "wife_01",
        "speaker": "Wife",
        "text": "Please, find our child!",
        "next": "wife_02"
      },
      {
        "id": "wife_02",
        "speaker": "Wife",
        "text": "Head to the city and find the local mage.",
        "next": null
      }
    ]
  }
  ```
- [x] Create `DialogueLine.cs`, `DialogueTree.cs`, `DialogueOption.cs` data classes
- [x] Create `DialogueService.cs` implementing `IDialogueService`:
  - `LoadDialogue(string npcId) → DialogueTree`
  - `GetLine(string lineId) → DialogueLine`
  - `GetNextLine(string currentLineId) → DialogueLine?`
- [x] Create `DialogueController.cs` — manages conversation flow:
  - `StartConversation(string npcId)`
  - `Advance()` — moves to next line or ends conversation
  - `EndConversation()`
  - Event: `OnConversationStarted`, `OnLineChanged(DialogueLine)`, `OnConversationEnded`
- [x] Create `DialogueBox.tscn` — UI panel with NPC name, dialogue text (typewriter effect), `[E] Continue` prompt
- [x] Typewriter effect: characters appear one-by-one at configurable speed; pressing `interact` skips to full line
- [x] Dialogue boxes use approved palette colors
- [x] Game world does NOT pause during dialogue (unless quest cutscene)
- [x] Trigger auto-save on `OnConversationEnded` for story-critical NPC dialogues (calls `ISaveDataService.Save`)

**Acceptance Criteria:**

- Dialogue box appears centered-bottom of screen
- NPC name displayed above dialogue text
- Typewriter effect plays; skippable on button press
- Conversation advances one line per `interact` press
- Conversation ends correctly on final line (no null-reference)

**Tests Required:**

```csharp
// DialogueServiceTest.cs
[Test] public void DialogueService_GetLine_ReturnsCorrectText() {
    var fs = new MockFileSystem(new Dictionary<string, string> {
        ["res://src/Assets/Data/dialogues/wife.json"] = WifeDialogueJson
    });
    var svc = new DialogueService(fs);
    svc.LoadDialogue("wife");
    var line = svc.GetLine("wife_01");
    Assert.AreEqual("Please, find our child!", line.Text);
}
[Test] public void DialogueService_GetNextLine_FollowsChain() {
    var svc = CreateDialogueService(WifeDialogueJson);
    svc.LoadDialogue("wife");
    var next = svc.GetNextLine("wife_01");
    Assert.AreEqual("wife_02", next.Id);
}
[Test] public void DialogueService_GetNextLine_ReturnsNull_AtEnd() {
    var svc = CreateDialogueService(WifeDialogueJson);
    svc.LoadDialogue("wife");
    var next = svc.GetNextLine("wife_02");
    Assert.IsNull(next);
}
// DialogueControllerTest.cs
[Test] public void DialogueController_StartConversation_RaisesStartedEvent() {
    bool started = false;
  var ctrl = new DialogueController(CreateDialogueService(WifeDialogueJson));
    ctrl.OnConversationStarted += () => started = true;
    ctrl.StartConversation("wife");
    Assert.IsTrue(started);
}
[Test] public void DialogueController_Advance_AtLastLine_EndsConversation() {
    bool ended = false;
  var ctrl = new DialogueController(CreateDialogueService(SingleLineDialogueJson));
    ctrl.OnConversationEnded += () => ended = true;
    ctrl.StartConversation("wife");
    ctrl.Advance();
    Assert.IsTrue(ended);
}
```

---

**Sprint 6 Summary:**

| Story                    | Points | Owner     |
| ------------------------ | ------ | --------- |
| S6-01 Full Game HUD ✅   | 8      | Developer |
| S6-02 Pause Menu ✅      | 3      | Developer |
| S6-03 NPC Framework ✅   | 8      | Lead Dev  |
| S6-04 Dialogue System ✅ | 8      | Developer |
| **Total**                | **27** |           |

---

## Phase 2 — Quest System & Story Framework

---

## Sprint 7 — Quest System, Event Bus & Cutscene Framework

**Duration:** 2 weeks | **Dates:** Week 15–16  
**Goal:** Quest journal tracks player progress; global event bus drives all narrative hooks;
cutscene system can trigger story sequences. These form the backbone of all story content.

---

### S7-01 — Global Event Bus

**Type:** System / Architecture  
**Assignee:** Lead Developer  
**Estimate:** 5 points
**Status: ✅ COMPLETED**

**Tasks:**

- [x] Create `EventBus.cs` as a pure C# singleton (injected via DI, not Godot autoload):
  - Typed `Publish<TEvent>(TEvent e)` — broadcasts event to all subscribers
  - Typed `Subscribe<TEvent>(Action<TEvent> handler)` — registers listener
  - `Unsubscribe<TEvent>(Action<TEvent> handler)` — deregisters listener
  - `Clear()` — removes all subscriptions (for test teardown)
- [x] Define initial game events:
  - `PlayerHealthChangedEvent(float newHealth, float maxHealth)`
  - `QuestStartedEvent(string questId)`
  - `QuestObjectiveCompletedEvent(string questId, string objectiveId)`
  - `QuestCompletedEvent(string questId)`
  - `NpcInteractionStartedEvent(string npcId)`
  - `AreaTransitionEvent(string fromArea, string toArea)`
  - `PlayerDiedEvent`
  - `ItemPickedUpEvent(string itemId, int quantity)`
- [x] New inter-system integrations communicate through `EventBus` instead of direct system references
- [x] `GameHudNode` subscribes to `PlayerHealthChangedEvent` and triggers a red damage-flash Tween on the health bar _(moved from S6-01)_

**Acceptance Criteria:**

- Publisher does not need a reference to subscriber
- Multiple subscribers receive the same event independently
- Unsubscribing prevents further delivery
- EventBus is fully testable without Godot engine

**Tests Required:**

```csharp
// EventBusTest.cs
[Test] public void EventBus_Subscribe_ReceivesPublishedEvent() {
    var bus = new EventBus();
    int received = 0;
    bus.Subscribe<QuestStartedEvent>(_ => received++);
    bus.Publish(new QuestStartedEvent("q_kidnapped"));
    Assert.AreEqual(1, received);
}
[Test] public void EventBus_MultipleSubscribers_AllReceive() {
    var bus = new EventBus();
    int a = 0, b = 0;
    bus.Subscribe<QuestStartedEvent>(_ => a++);
    bus.Subscribe<QuestStartedEvent>(_ => b++);
    bus.Publish(new QuestStartedEvent("q_seek_mage"));
    Assert.AreEqual(1, a);
    Assert.AreEqual(1, b);
}
[Test] public void EventBus_Unsubscribe_StopsDelivery() {
    var bus = new EventBus();
    int count = 0;
    Action<QuestStartedEvent> handler = _ => count++;
    bus.Subscribe<QuestStartedEvent>(handler);
    bus.Unsubscribe<QuestStartedEvent>(handler);
    bus.Publish(new QuestStartedEvent("q_kidnapped"));
    Assert.AreEqual(0, count);
}
```

---

### S7-02 — Quest Data & Quest Service

**Type:** System  
**Assignee:** Developer  
**Estimate:** 8 points
**Status: ✅ COMPLETED**

**Tasks:**

- [x] Define quest data format in JSON:
  ```json
  {
    "id": "q_kidnapped",
    "title": "Kidnapped",
    "objectives": [
      { "id": "wake_up", "text": "Wake up", "required": true },
      {
        "id": "find_portal",
        "text": "Find where the portal was",
        "required": true
      },
      { "id": "talk_to_wife", "text": "Talk to your wife", "required": true }
    ],
    "rewards": [],
    "triggers_quest": "q_seek_mage"
  }
  ```
- [x] Create data classes: `QuestData.cs`, `QuestObjective.cs`, `QuestReward.cs`
- [x] Create `QuestState` enum: `NotStarted`, `Active`, `Completed`, `Failed`
- [x] Create `QuestService.cs` implementing `IQuestService`:
  - `StartQuest(string questId)`
  - `CompleteObjective(string questId, string objectiveId)`
  - `CompleteQuest(string questId)`
  - `GetQuestState(string questId) → QuestState`
  - `GetActiveQuests() → List<QuestData>`
  - `GetActiveObjectives(string questId) → List<QuestObjective>`
  - Publishes appropriate `EventBus` events on state changes
- [x] Create `QuestDatabase.cs` — loads all quest JSON files from `res://src/Assets/Data/Quests/`
- [x] Implement all 5 main quests as JSON data files (stubs — full dialogue content in Sprint 14)
- [x] Apply loaded `SaveData.QuestStates` to `QuestService` on game load (load-game integration)

**Acceptance Criteria:**

- Starting a quest makes it appear in active quests list
- Completing all objectives automatically completes the quest
- Completed quest triggers the next quest in chain
- Quest state is serializable (integrates with SaveService)

**Tests Required:**

```csharp
// QuestServiceTest.cs
[Test] public void QuestService_StartQuest_ChangesStateTo_Active() {
    var svc = new QuestService(new MockQuestDatabase(), new EventBus());
    svc.StartQuest("q_kidnapped");
    Assert.AreEqual(QuestState.Active, svc.GetQuestState("q_kidnapped"));
}
[Test] public void QuestService_StartQuest_PublishesStartedEvent() {
    var bus = new EventBus();
    string publishedId = null;
    bus.Subscribe<QuestStartedEvent>(e => publishedId = e.QuestId);
    var svc = new QuestService(new MockQuestDatabase(), bus);
    svc.StartQuest("q_kidnapped");
    Assert.AreEqual("q_kidnapped", publishedId);
}
[Test] public void QuestService_AllObjectivesComplete_CompletesQuest() {
    var svc = new QuestService(new MockQuestDatabase(), new EventBus());
    svc.StartQuest("q_kidnapped");
    svc.CompleteObjective("q_kidnapped", "wake_up");
    svc.CompleteObjective("q_kidnapped", "find_portal");
    svc.CompleteObjective("q_kidnapped", "talk_to_wife");
    Assert.AreEqual(QuestState.Completed, svc.GetQuestState("q_kidnapped"));
}
[Test] public void QuestService_CompletedQuest_TriggersNextQuest() {
    var bus = new EventBus();
    string nextStarted = null;
    bus.Subscribe<QuestStartedEvent>(e => nextStarted = e.QuestId);
    var svc = new QuestService(new MockQuestDatabase(), bus);
    svc.StartQuest("q_kidnapped");
    // ... complete all objectives
    Assert.AreEqual("q_seek_mage", nextStarted);
}
```

---

### S7-03 — Quest Journal UI

**Type:** UI  
**Assignee:** Developer  
**Estimate:** 5 points
**Status: ✅ COMPLETED**

**Tasks:**

- [x] Create `QuestJournal.tscn` — opened via `inventory` input action (or separate `journal` key)
- [x] Two-panel layout: left = quest list, right = selected quest details + objectives
- [x] Quest list shows: Active quests (gold color), Completed quests (grayed out)
- [x] Detail panel shows: quest title, description, objective list with checkboxes
- [x] Create `QuestJournalController.cs`:
  - Subscribes to `QuestStartedEvent`, `QuestObjectiveCompletedEvent`, `QuestCompletedEvent`
  - Refreshes display automatically when events arrive
- [x] Pause game while journal is open
- [x] Quest objective HUD panel fades in via Tween when `SetQuestObjective` is called _(moved from S6-01)_

**Acceptance Criteria:**

- New quests appear automatically without restart
- Completed objectives show a checkmark
- Completed quests move to a separate "Completed" section
- Journal can be closed with `inventory` key or `ESC`

**Tests Required:**

```csharp
// QuestJournalControllerTest.cs
[Test] public void Journal_OnQuestStarted_AddedToActiveList() {
    var bus = new EventBus();
    var ctrl = new QuestJournalController(bus);
    bus.Publish(new QuestStartedEvent("q_kidnapped"));
    Assert.IsTrue(ctrl.ActiveQuestIds.Contains("q_kidnapped"));
}
[Test] public void Journal_OnQuestCompleted_MovesToCompletedList() {
    var bus = new EventBus();
    var ctrl = new QuestJournalController(bus);
    bus.Publish(new QuestStartedEvent("q_kidnapped"));
    bus.Publish(new QuestCompletedEvent("q_kidnapped"));
    Assert.IsFalse(ctrl.ActiveQuestIds.Contains("q_kidnapped"));
    Assert.IsTrue(ctrl.CompletedQuestIds.Contains("q_kidnapped"));
}
```

---

### S7-04 — Cutscene Framework

**Type:** System / Gameplay  
**Assignee:** Developer  
**Estimate:** 5 points

**Tasks:**

- [x] Create `ICutscene` interface with `Play(Action onComplete)` method
- [x] Create `CutsceneSequencer.cs`:
  - Accepts list of `ICutsceneStep` items (pan camera, show dialogue, fade, wait, trigger event)
  - Plays each step in sequence, waits for completion
  - Publishes `CutsceneStartedEvent` and `CutsceneEndedEvent` via EventBus
  - Locks player input during cutscene (`IInputHandler.IsBlocked = true`)
- [x] Implement concrete steps:
  - `FadeStep(float duration, CutsceneColor targetColor)` — screen fade in/out
  - `WaitStep(float seconds)` — simple delay
  - `DialogueStep(string npcId, string lineId)` — plays one dialogue line
  - `CameraPanStep(CutscenePosition target, float duration)` — pans camera to position
  - `PublishEventStep<TEvent>(TEvent e)` — fires an EventBus event at a point in sequence
- [x] Intro cutscene (mage attack scene) implemented as first use case — plays on new game start

**Acceptance Criteria:**

- Cutscene steps play in order and wait for each to finish before the next
- Player cannot move during a cutscene
- Fade in/out completes correctly without rendering artifact
- EventBus events fire at the correct point in sequence

**Tests Required:**

```csharp
// CutsceneSequencerTest.cs
[Test] public void Sequencer_PlaysStepsInOrder() {
    var order = new List<int>();
    var steps = new List<ICutsceneStep> {
        new MockStep(() => order.Add(1)),
        new MockStep(() => order.Add(2)),
        new MockStep(() => order.Add(3))
    };
    var seq = new CutsceneSequencer(steps, new MockInputHandler());
    seq.Play(() => {});
    Assert.AreEqual(new[] { 1, 2, 3 }, order);
}
[Test] public void Sequencer_BlocksInput_DuringPlay() {
    var input = new MockInputHandler();
    var seq = new CutsceneSequencer(new List<ICutsceneStep>(), input);
    seq.Play(() => {});
    Assert.IsTrue(input.IsBlocked);
}
[Test] public void Sequencer_UnblocksInput_OnComplete() {
    var input = new MockInputHandler();
    var step = new MockInstantStep();
    var seq = new CutsceneSequencer(new List<ICutsceneStep> { step }, input);
    bool done = false;
    seq.Play(() => done = true);
    step.Complete();
    Assert.IsTrue(done);
    Assert.IsFalse(input.IsBlocked);
}
```

---

**Sprint 7 Summary:**

| Story                       | Points | Owner     |
| --------------------------- | ------ | --------- |
| S7-01 Event Bus ✅          | 5      | Lead Dev  |
| S7-02 Quest System ✅       | 8      | Developer |
| S7-03 Quest Journal UI ✅   | 5      | Developer |
| S7-04 Cutscene Framework ✅ | 5      | Developer |
| **Total**                   | **23** |           |

---

## Phase 3 — World Expansion

> **Goal:** Build all 6 game areas (cottage already done). Connect them with transitions.
> Artist works on area-specific tiles and props in parallel with developer area construction.

---

## Sprint 8 — Farm, Forest Path & Area Transitions

**Duration:** 2 weeks | **Dates:** Week 17–18  
**Goal:** Farm area and Forest Path area playable; area transition system implemented;
player can walk from Cottage → Farm → Forest Path.

---

### S8-01 — Area Transition System

**Type:** System / Gameplay  
**Assignee:** Lead Developer  
**Estimate:** 5 points

**Tasks:**

- [x] Create `AreaTransitionNode.cs` — `Area2D`-based trigger zone placed at scene edges:
  - `TargetArea` (string scene path)
  - `SpawnPointId` (string) — named spawn point in target scene
  - `TransitionType`: `Instant`, `FadeToBlack`, `FadeToWhite`
- [x] Create `AreaTransitionService.cs` implementing `IAreaTransitionService`:
  - On trigger: fade out → unload current scene → load target scene → spawn at named point → fade in
  - Publishes `AreaTransitionEvent` to EventBus
  - Saves current game state before transition
- [x] Add `SpawnPoint` nodes (named `Marker2D` markers) to all existing area scenes
- [x] Wire Cottage scene southern boundary → Forest Path scene northern entrance
- [x] Wire Cottage scene eastern boundary → Farm scene western entrance
- [x] Apply `SaveData.PlayerX` / `SaveData.PlayerY` to override default spawn point when starting from a loaded save

**Acceptance Criteria:**

- Fade-to-black transition hides tile-pop during scene load
- Player spawns at correct entry point in new area
- Game state is auto-saved on transition
- No null-reference errors during transition

**Tests Required:**

```csharp
// AreaTransitionServiceTest.cs
[Test] public void Transition_PublishesEvent_OnTrigger() {
    var bus = new EventBus();
    string fromArea = null, toArea = null;
    bus.Subscribe<AreaTransitionEvent>(e => { fromArea = e.FromArea; toArea = e.ToArea; });
    var svc = new AreaTransitionService(bus, new MockSceneLoader(), new MockSaveService());
    svc.TriggerTransition("cottage", "forest_path", spawnId: "north_entrance");
    Assert.AreEqual("cottage", fromArea);
    Assert.AreEqual("forest_path", toArea);
}
[Test] public void Transition_SavesGameState_BeforeTransition() {
    var saveSvc = new MockSaveService();
    var svc = new AreaTransitionService(new EventBus(), new MockSceneLoader(), saveSvc);
    svc.TriggerTransition("cottage", "forest_path", spawnId: "north_entrance");
    Assert.IsTrue(saveSvc.SaveWasCalled);
}
```

---

### S8-02 — Farm Area Scene

**Type:** Level Design / Art  
**Assignee:** Level Designer + Artist  
**Estimate:** 8 points

**Tasks:**

- [x] Create 5 new tile sprites for farm area (Artist):
  - `tile_crop_young.png` — early crop growth
  - `tile_crop_mature.png` — full grown crop
  - `tile_soil_dry.png` — untended earth
  - `tile_irrigation.png` — water channel edge
  - `tile_hay.png` — straw ground cover
- [x] Create 3 new props (Artist):
  - `prop_barn.png` — large barn structure (multi-tile)
  - `prop_scarecrow.png` — field scarecrow
  - `prop_plow.png` — wooden plow tool
- [x] Build `Scene_Farm.tscn` — 40×25 tile grid:
  - Crop fields (6×4 blocks of `tile_crop_mature`)
  - Irrigation ditch (`tile_irrigation` running east-west)
  - Barn in northeast corner
  - Scarecrow at field center
  - Plow near barn entrance
  - Dirt path connecting to Cottage (west) and Forest Path (north)
- [x] All collision shapes configured
- [x] Transition zones to Cottage (west) and Forest Path (north)
- [x] Run palette validation against all new sprites (`tools/generate_s802_assets.py`)

**Acceptance Criteria:**

- Farm scene renders correctly, no tile gaps
- Player can navigate full farm without getting stuck
- Palette compliance passes for all new assets
- Transition zones lead to correct destinations

---

### S8-03 — Forest Path Area Scene

**Type:** Level Design / Art  
**Assignee:** Level Designer + Artist  
**Estimate:** 8 points

**Tasks:**

- [x] Create 4 new tile sprites (Artist):
  - `tile_forest_floor.png` — moss/leaves ground
  - `tile_forest_shadow.png` — canopy shadow overlay
  - `tile_mud.png` — wet earth path
  - `tile_rock_small.png` — rocky ground
- [x] Create 4 new props (Artist):
  - `prop_dense_tree.png` — solid oak (impassable)
  - `prop_fallen_log.png` — fallen tree (partial obstacle)
  - `prop_mushrooms.png` — decorative cluster
  - `prop_boulder.png` — large rock (impassable)
- [x] Build `Scene_ForestPath.tscn` — 35×50 tile grid (taller than wide — north-south corridor):
  - Winding dirt path (`tile_dirt`) running north-south
  - Dense trees flanking path (impassable wall of `prop_dense_tree`)
  - Stream crossing at midpoint (decorative — no swimming)
  - Fallen log as partial obstacle (walk-around or vault placeholder)
  - 2 enemy encounter positions (empty for now — enemies added Sprint 13)
  - Optional item pickup location marker
- [x] Transition zones: south → Farm, north → City outskirts
- [x] Run palette validation against all new sprites (`tools/generate_s803_assets.py`)

**Acceptance Criteria:**

- Forest path is navigable north-to-south without getting stuck
- Dense tree walls are fully impassable
- PaletteValidator passes all new sprites
- Scene renders dense atmospheric forest feel

---

**Sprint 8 Summary:**

| Story                        | Points | Owner                |
| ---------------------------- | ------ | -------------------- |
| S8-01 Area Transition Sys ✅ | 5      | Lead Dev             |
| S8-02 Farm Area ✅           | 8      | Level Designer + Art |
| S8-03 Forest Path Area ✅    | 8      | Level Designer + Art |
| **Total**                    | **21** |                      |

---

## Sprint 9 — City Area & Mage's Tower

**Duration:** 2 weeks | **Dates:** Week 19–20  
**Goal:** City hub area fully playable with key NPCs and buildings; Mage's Tower interior accessible.

---

### S9-01 — City Tile & Prop Art Pack

**Type:** Art  
**Assignee:** Artist  
**Estimate:** 8 points

**Description:** Create all city-specific visual assets. City must feel architecturally distinct from the cottage area — larger stone buildings, cobblestone streets, market stalls.

**New Tiles:**

| Tile Name         | File                  | Primary Colors       |
| ----------------- | --------------------- | -------------------- |
| Cobblestone       | `tile_cobble.png`     | `#5a5a5a`, `#8b7355` |
| Cobble variation  | `tile_cobble_var.png` | Same + cracks        |
| City stone floor  | `tile_city_stone.png` | `#5a5a5a`, `#3d3d3d` |
| City wall (front) | `tile_city_wall.png`  | `#5a5a5a`, `#8b7355` |
| City roof tile    | `tile_city_roof.png`  | `#3d3d3d`, `#5c3d2e` |
| Market stall top  | `tile_stall_top.png`  | `#8b7355`, `#ffd700` |

**New Props:**

| Prop Name          | File                    |
| ------------------ | ----------------------- |
| Lamp post (lit)    | `prop_lamppost.png`     |
| City fountain      | `prop_fountain.png`     |
| Market stall       | `prop_market_stall.png` |
| Notice board       | `prop_notice_board.png` |
| City gate          | `prop_city_gate.png`    |
| Tower wall section | `prop_tower_wall.png`   |
| Tower door         | `prop_tower_door.png`   |

**Tasks:**

- [x] Create six city tiles and seven city props using the approved palette
- [x] Register city asset dimensions, palette metadata, and TileSet sources
- [x] Validate all new sprite dimensions and pixel colors (`tools/generate_s901_assets.py`)

**Acceptance Criteria:**

- All tiles render correctly as isometric diamonds
- PaletteValidator passes all assets
- City props are clearly larger / more ornate than cottage props

---

### S9-02 — City Area Scene

**Type:** Level Design  
**Assignee:** Level Designer  
**Estimate:** 13 points

**Description:** The city is the largest area — hub for NPCs, shops, and quest information. Build in two sub-scenes loaded together: city exterior + market district.

**Tasks:**

- [x] Build `Scene_City.tscn` — 60×60 tile grid:
  - **South entrance** — city gate from forest road
  - **Market District** (south-central): 3–4 market stalls, `prop_fountain` at center square
  - **Residential District** (east) — tightly packed buildings with narrow streets
  - **Mage's District** (north) — quieter, tower visible in distance
  - **Guard posts** at gate and key intersections (NPC placeholders)
  - Lamp posts along main street (decorative, no lighting system yet)
  - Notice board at entrance square
- [x] Transition zones: south → Forest Path, north-inner → Mage's Tower entrance
- [x] Place NPC anchor points: Merchant (market stall), City Guard (gate), Townsperson × 3
- [x] All buildings impassable; doors are marked but non-functional (full interiors in future scope)
- [x] Mage's Tower visually dominates north quarter (multi-tile `prop_tower_wall`)
- [x] Load the Market District as a city sub-scene with prop placement markers

**Acceptance Criteria:**

- City is fully navigable without getting stuck between props
- Area feels distinct from forest and cottage
- Transition to Forest Path (south) and Mage's Tower (north) work correctly
- NPC anchor nodes present for Sprint 14 dialogue implementation

---

### S9-03 — Mage's Tower Scene

**Type:** Level Design  
**Assignee:** Level Designer  
**Estimate:** 5 points

**Tasks:**

- [x] Build `Scene_MagesTower.tscn` — two-room layout (exterior + interior):
  - **Exterior approach:** narrow cobblestone path, tower facade, guarded entrance
  - **Interior (ground floor):** bookshelves, alchemy table, fireplace, portal circle on floor
  - `prop_portal_inactive.png` — stone circle with faint glowing runes (placeholder sprite)
  - `prop_bookshelf.png` — prop for tower walls
  - `prop_alchemy_table.png` — prop for tower interior
- [x] Create required art props (Artist): `prop_portal_inactive.png`, `prop_bookshelf.png`, `prop_alchemy_table.png`, plus the fireplace sprite shown in the interior layout
- [x] Tower interior collision: narrow walkable path between furniture
- [x] Local Mage NPC anchor point inside tower
- [x] Transition: exterior ↔ interior (door), interior → City (exit)

**Acceptance Criteria:**

- Tower exterior and interior both render correctly
- Player can navigate interior around obstacles
- Local Mage NPC anchor positioned for Sprint 14

---

**Sprint 9 Summary:**

| Story                  | Points | Owner          |
| ---------------------- | ------ | -------------- |
| S9-01 City Art Pack ✅ | 8      | Artist         |
| S9-02 City Area ✅     | 13     | Level Designer |
| S9-03 Mage's Tower ✅  | 5      | Level Designer |
| **Total**              | **26** |                |

---

## Sprint 10 — Portal Chamber & Full World Navigation

**Duration:** 2 weeks | **Dates:** Week 21–22  
**Goal:** Final game area built; player can walk uninterrupted from Cottage to Portal Chamber;
area transition chain is fully tested end-to-end.

---

### S10-01 — Portal Chamber Scene

**Type:** Level Design / Art  
**Assignee:** Level Designer + Artist  
**Estimate:** 8 points

**Tasks:**

- [x] Create unique tile set for Portal Chamber (otherworldly aesthetic):
  - `tile_void_floor.png` — dark purple/black cracked stone (`#2a1a4a`, `#1a1a1a`)
  - `tile_rune_floor.png` — glowing rune inlay using approved palette colors (`#2a1a4a`, `#ffd700`, `#cccccc`)
- [x] Create props:
  - `prop_portal_active.png` — swirling active portal (4-frame animated sprite)
  - `prop_magic_pillar.png` — ornate dark pillar
  - `prop_chains.png` — decorative hanging chains
  - `prop_child_cage.png` — cage where child is held (boss arena prop)
- [x] Build `Scene_PortalChamber.tscn` — 30×30 grid:
  - Central raised platform with active portal
  - Surrounding ring of magic pillars
  - Child cage at far end (north)
  - Boss arena: open space for combat
  - Entrance portal (south — where player arrives)
- [x] Animate `prop_portal_active.png` (AnimatedSprite2D, 4 frames, loop)
- [x] PaletteValidator pass for all new assets (`tools/generate_s1001_assets.py`)

**Acceptance Criteria:**

- Portal Chamber has a visually distinct, otherworldly feel
- Active portal animation loops smoothly
- Arena is open enough for future combat (Sprint 12/13)
- Transition from Mage's Tower (via portal activation) functional

---

### S10-02 — World Navigation End-to-End Test

**Type:** QA / Integration  
**Assignee:** Lead Developer  
**Estimate:** 5 points

**Tasks:**

- [x] Write end-to-end navigation test simulating player traversing all areas in sequence:
  ```
  Cottage → Farm → Forest Path → City → Mage's Tower → Portal Chamber
  ```
- [x] Verify all transition zones fire correct events
- [x] Verify player spawns at correct point in each area
- [x] Verify save state updates correctly at each transition
- [x] Test reverse navigation (walk back through areas)
- [x] Performance: verify 60 FPS maintained in all areas (300 frames per scene via Godot `--print-fps` on Apple M1; 60 FPS average)

**Tests Required:**

```csharp
// WorldNavigationTest.cs
[Test] public void Navigation_Cottage_To_Farm_TransitionWorks() {
    // Simulate player reaching transition zone
    // Assert correct scene loaded + spawn point
}
[Test] public void Navigation_AllAreas_HaveSpawnPoints() {
    var areas = new[] { "cottage", "farm", "forest_path", "city",
                        "mages_tower", "portal_chamber" };
    foreach (var area in areas)
        Assert.IsNotNull(SceneRegistry.GetSpawnPoint(area, "default"),
            $"Missing spawn in: {area}");
}
[Test] public void Navigation_TransitionEvent_ContainsCorrectAreaNames() { ... }
```

---

### S10-03 — Minimap System

**Type:** UI / System  
**Assignee:** Developer  
**Estimate:** 5 points

**Tasks:**

- [x] Create `MinimapController.cs`:
  - Renders simplified top-down overview of current area (sub-viewport or pre-rendered texture)
  - Player dot (white pixel) shows current position, updating every frame
  - Area name displayed above minimap
  - Toggle show/hide with a keybind (default: `M`)
- [x] Each area has a `minimap_texture` resource (64×64 px overview PNG per area)
- [x] Minimap does NOT show enemies or NPCs (static map only for this scope)
- [x] Connect to `AreaTransitionEvent` to switch minimap texture on area change

**Acceptance Criteria:**

- Player dot moves in sync with player world position
- Minimap switches texture on area transition
- Minimap can be toggled on/off

**Tests Required:**

```csharp
// MinimapControllerTest.cs
[Test] public void Minimap_PlayerDot_UpdatesOnPositionChange() {
    var ctrl = new MinimapController(new EventBus(), MainMenuConfig.CityScenePath);
    ctrl.UpdatePlayerPosition(0f, 960f); // center of the City bounds
    Assert.AreEqual(new MinimapPoint(32f, 32f), ctrl.PlayerDotPosition);
}
[Test] public void Minimap_OnAreaTransition_SwitchesTexture() {
    var bus = new EventBus();
    var ctrl = new MinimapController(bus);
    bus.Publish(new AreaTransitionEvent(MainMenuConfig.ContinueScenePath,
                      MainMenuConfig.FarmScenePath));
    Assert.AreEqual("farm", ctrl.CurrentAreaId);
}
```

---

**Sprint 10 Summary:**

| Story                           | Points | Owner                |
| ------------------------------- | ------ | -------------------- |
| S10-01 Portal Chamber ✅        | 8      | Level Designer + Art |
| S10-02 World Navigation Test ✅ | 5      | Lead Dev             |
| S10-03 Minimap System ✅        | 5      | Developer            |
| **Total**                       | **18** |                      |

---

## Phase 4 — Gameplay Systems

> **Goal:** Equip the player, give them items, and let them fight.
> These sprints implement the full gameplay loop beyond exploration, with a visual
> world-object remediation sprint before combat.

---

## Sprint 11 — Inventory, Equipment & Items

**Duration:** 2 weeks | **Dates:** Week 23–24  
**Goal:** Player can pick up items, equip weapons and clothing, and see visual changes
on the character sprite. Tinctures (potions) restore health.

---

### S11-01 — Item Data System

**Type:** System  
**Assignee:** Developer  
**Estimate:** 5 points

**Tasks:**

- [x] Define `ItemDefinition.cs` (pure data, no Godot dependency):
  - `Id` (string), `DisplayName`, `Description`, `ItemType` (enum), `MaxStackSize`, `IconTexturePath`
  - `ItemType` enum: `Weapon`, `Armor`, `Consumable`, `Artifact`, `Key`
- [x] Create `ItemDatabase.cs` — loads all item definitions from `res://src/Assets/Data/Items/items.json`
- [x] Create `InventoryItem.cs` — runtime instance: `ItemDefinition + Quantity`
- [x] Define initial item catalog (JSON):
  - Weapons: `item_sword_basic`, `item_bow_basic`, `item_shield_basic`
  - Armor: `item_tunic_peasant`, `item_tunic_leather`
  - Consumables: `item_tincture_small` (restores 25 HP), `item_tincture_large` (restores 75 HP)
  - Artifacts: `item_portal_key` (quest item)

**Tests Required:**

Test coverage: `ItemDatabaseTest.cs` (27 cases).

```csharp
// ItemDatabaseTest.cs
[Test] public void ItemDatabase_LoadsCorrectly_HasExpectedItems() {
    var fileSystem = new MockFileSystem(new Dictionary<string, string> {
        [ItemDatabase.DefaultFilePath] = SampleItemCatalogJson
    });
    var db = new ItemDatabase(fileSystem);
    Assert.IsNotNull(db.GetItem("item_sword_basic"));
    Assert.IsNotNull(db.GetItem("item_tincture_small"));
}
[Test] public void Item_Sword_HasCorrectType() {
    var fileSystem = new MockFileSystem(new Dictionary<string, string> {
        [ItemDatabase.DefaultFilePath] = SampleItemCatalogJson
    });
    var db = new ItemDatabase(fileSystem);
    Assert.AreEqual(ItemType.Weapon, db.GetItem("item_sword_basic").ItemType);
}
```

---

### S11-02 — Inventory Manager

**Type:** System  
**Assignee:** Developer  
**Estimate:** 5 points

**Tasks:**

- [x] Create `InventoryManager.cs` implementing `IInventoryManager`:
  - `AddItem(string itemId, int quantity = 1) → bool` — returns false if full
  - `RemoveItem(string itemId, int quantity = 1) → bool`
  - `HasItem(string itemId, int minQuantity = 1) → bool`
  - `GetItem(string itemId) → InventoryItem?`
  - `GetAllItems() → List<InventoryItem>`
  - `MaxSlots = 20` (configurable via Constants)
  - Publishes `ItemPickedUpEvent` on add, `ItemRemovedEvent` on remove
- [x] Create `InventoryScreen.tscn` — 4×5 grid of item slots; item icon + quantity overlay
- [x] Item tooltip on hover: name, description, type
- [x] "Use" button on consumables, "Equip" button on equippable items (published as typed requests for S11-03 handlers)
- [x] Accessible via `inventory` input (pauses game)

**Acceptance Criteria:**

- Adding an item to a full inventory returns false and does not add the item
- Stacking: adding to an existing item stack increments quantity
- Removing more than available quantity returns false

**Tests Required:**

```csharp
// InventoryManagerTest.cs
[Test] public void Inventory_AddItem_Succeeds_WhenSpaceAvailable() {
    var inv = new InventoryManager(maxSlots: 5, new MockItemDatabase());
    bool result = inv.AddItem("item_tincture_small", 1);
    Assert.IsTrue(result);
    Assert.IsTrue(inv.HasItem("item_tincture_small"));
}
[Test] public void Inventory_AddItem_Fails_WhenFull() {
    var inv = new InventoryManager(maxSlots: 1, new MockItemDatabase());
    inv.AddItem("item_sword_basic", 1);
    bool result = inv.AddItem("item_bow_basic", 1); // different item
    Assert.IsFalse(result);
}
[Test] public void Inventory_AddItem_StacksExistingItem() {
    var inv = new InventoryManager(maxSlots: 5, new MockItemDatabase());
    inv.AddItem("item_tincture_small", 1);
    inv.AddItem("item_tincture_small", 2);
    Assert.AreEqual(3, inv.GetItem("item_tincture_small").Quantity);
}
[Test] public void Inventory_RemoveItem_MoreThanAvailable_ReturnsFalse() {
    var inv = new InventoryManager(maxSlots: 5, new MockItemDatabase());
    inv.AddItem("item_tincture_small", 1);
    bool result = inv.RemoveItem("item_tincture_small", 5);
    Assert.IsFalse(result);
}
```

---

### S11-03 — Equipment System

**Type:** System / Gameplay  
**Assignee:** Developer  
**Estimate:** 8 points

**Tasks:**

- [x] Create `EquipmentSlot` enum: `Weapon`, `OffHand`, `Armor`, `Head`
- [x] Create `EquipmentManager.cs` implementing `IEquipmentManager`:
  - `Equip(string itemId, EquipmentSlot slot) → bool`
  - `Unequip(EquipmentSlot slot) → InventoryItem?`
  - `GetEquipped(EquipmentSlot slot) → InventoryItem?`
  - `IsSlotOccupied(EquipmentSlot slot) → bool`
  - Validates item type and explicit slot metadata (sword → Weapon, shield → OffHand, etc.)
  - Publishes `EquipmentChangedEvent(EquipmentSlot, string? newItemId)`
- [x] Create `PlayerHealthManager.cs` implementing `IPlayerHealthManager`:
  - `MaxHealth`, `CurrentHealth`
  - `TakeDamage(float amount)`
  - `Heal(float amount)`
  - `IsDead → bool`
  - Publishes `PlayerHealthChangedEvent` and `PlayerDiedEvent` via EventBus
- [x] On `EquipmentChangedEvent`: HUD equipment display updates
- [x] On `item_tincture_small` used from inventory: calls `PlayerHealthManager.Heal(25f)` via catalog `health_restore`
- [x] Player character sprite layer updates to show equipped weapon icon (overlay sprite)
- [x] Persist inventory, equipment, and current health through `GameSession` and `SaveData` across area transitions and save/load
- [x] Persist inventory, equipment, and current health across area transitions and save/load through `GameSession` snapshots

**Acceptance Criteria:**

- Equipping a sword updates HUD weapon icon within 1 frame
- Equipping a shield in the Weapon slot fails (wrong slot)
- Using a small tincture heals exactly 25 HP (not above max)
- Dying triggers `PlayerDiedEvent`
- Inventory, equipped slots, and health survive area transitions and selected save/load

**Tests Required:**

```csharp
// EquipmentManagerTest.cs
[Test] public void Equipment_EquipSword_ToWeaponSlot_Succeeds() {
    var mgr = new EquipmentManager(new MockItemDatabase(), new MockInventoryManager());
    bool result = mgr.Equip("item_sword_basic", EquipmentSlot.Weapon);
    Assert.IsTrue(result);
    Assert.AreEqual("item_sword_basic", mgr.GetEquipped(EquipmentSlot.Weapon).Definition.Id);
}
[Test] public void Equipment_EquipShield_ToWeaponSlot_Fails() {
    var mgr = new EquipmentManager(new MockItemDatabase(), new MockInventoryManager());
    bool result = mgr.Equip("item_shield_basic", EquipmentSlot.Weapon);
    Assert.IsFalse(result);
}
// PlayerHealthManagerTest.cs
[Test] public void Health_TakeDamage_ReducesHealth() {
    var mgr = new PlayerHealthManager(maxHealth: 100f, new EventBus());
    mgr.TakeDamage(30f);
    Assert.AreEqual(70f, mgr.CurrentHealth, 0.001f);
}
[Test] public void Health_Heal_DoesNotExceedMaxHealth() {
    var mgr = new PlayerHealthManager(maxHealth: 100f, new EventBus());
    mgr.TakeDamage(20f);
    mgr.Heal(50f);
    Assert.AreEqual(100f, mgr.CurrentHealth, 0.001f);
}
[Test] public void Health_AtZero_IsDead() {
    var bus = new EventBus();
    var mgr = new PlayerHealthManager(maxHealth: 100f, bus);
    mgr.TakeDamage(100f);
    Assert.IsTrue(mgr.IsDead);
}
[Test] public void Health_AtZero_PublishesDiedEvent() {
    var bus = new EventBus();
    bool died = false;
    bus.Subscribe<PlayerDiedEvent>(_ => died = true);
    var mgr = new PlayerHealthManager(maxHealth: 100f, bus);
    mgr.TakeDamage(100f);
    Assert.IsTrue(died);
}
```

---

**Sprint 11 Summary:**

| Story                       | Points | Owner     |
| --------------------------- | ------ | --------- |
| S11-01 Item Data System ✅  | 5      | Developer |
| S11-02 Inventory Manager ✅ | 5      | Developer |
| S11-03 Equipment System ✅  | 8      | Developer |
| **Total**                   | **18** |           |

---

## Sprint 11A — Dimensional World Objects & Interior Visibility

**Duration:** 2 weeks | **Dates:** Week 25–26  
**Goal:** Make solid world objects read as three-dimensional isometric forms, and keep
characters and accessible interiors visible when roofs or walls would obstruct them.

> The Cottage currently draws its roof and wall as ground-plane tiles, leaving a
> freestanding-looking door. This sprint fixes the underlying visual approach across
> existing areas, not just the Cottage. Preserve existing story IDs by inserting 11A
> between S11 and S12.

---

### S11A-01 — World Object Visual Audit

**Type:** Art / Level Design<br>
**Assignee:** Artist + Level Designer<br>
**Estimate:** 3 points

**Tasks:**

- [x] Inspect Cottage, Farm, Forest Path, City, Mage's Tower, and Portal Chamber in a running build at the normal gameplay zoom.
- [x] Inventory solid objects that should have height: buildings and towers, walls and fences, wells, furniture, stalls, crates and hay bales, rocks, trees, pillars, cages, and other solid props actually present in each area.
- [x] Classify each object as ground-plane, upright sprite, or layered multi-tile structure. Record its footprint, expected height, player-scale reference, collision footprint, and whether it obscures the player or an accessible interior.
- [x] Capture before screenshots and identify missing or flat-looking faces, inconsistent scale, incorrect depth ordering, and visual/collision mismatches. Do not turn ground surfaces such as paths, floors, fields, and roof shadows into blocks.

**Acceptance Criteria:**

- Every existing area and each solid object type has an audit entry and an assigned remediation or an explicit reason it can remain unchanged.
- The Cottage house is identified as a priority, including roof, wall, door, and interior visibility.

**Audit progress — source inventory (visual verification pending):**

**Status: source audit complete; live visual verification pending.** The source
inventory now covers all six existing areas and explicitly assigns every solid
object type a dimensional treatment or a retention reason. It does not claim
runtime verification.

The Cottage is the priority finding: its door appeared freestanding on a floor
in a prior gameplay session, with the roof and wall reading as flat tiles. That
observation was not saved as an audit artifact. Farm, Forest Path, City, Mage's
Tower, and Portal Chamber still require live inspection and saved before
screenshots; visual scale, occlusion, depth ordering, and collision alignment
must not be treated as verified from code alone.

Reference scale: one isometric ground tile is 64 × 32 px; the player animation
frame is 64 × 24 px with an 8 × 8 px collision capsule. Sprite dimensions below
are source-image bounds, not measured opaque silhouettes or ground footprints.
For upright props, the configured cell is a placement anchor; the actual visual
footprint and whether it occludes the player remain to be measured in-game.
Expected height is expressed relative to the 24 px player frame, not a final
asset specification.

Collision key: **C** = Cottage circle of radius 6 px; **F** = Farm rectangle
`0.30 × sprite width` by `0.12 × sprite height`; **T** = Forest dense-tree
rectangle 64 × 32 px, otherwise `0.32 × width` by `0.14 × height`;
**Y** = City rectangle `0.32 × width` by `0.12 × height`; **M** = Tower and
Chamber rectangle `0.38 × width` by `0.14 × height`; **none** = no prop
collider created by that area's prop spawner. All collision dimensions are in
world pixels. Tile and building colliders are noted separately.

| Area and object | Current representation and footprint | Source image / intended height | Collision | Preliminary disposition |
| --- | --- | --- | --- | --- |
| Cottage house: roof, wall, floor, door | Ground-plane roof 4 × 1 cells, wall 4 × 1, floor 4 × 3; upright door at (14, 10) | Tiles 64 × 32; door 48 × 64; house should be taller than player | No house tile collision polygons in the TileSet; door: none | **Priority:** build raised walls and roof around the floor, attach the door, and add roof hiding and local wall cutaways; verify entrance and collisions. |
| Cottage fences and posts | Ground-plane fence strips around 5 × 5 farm; upright posts | Fence tiles 64 × 32; posts 16 × 32; fence should read below or around player height | Fence tiles have no TileSet collision polygons; posts: C | Replace flat fence strips with upright segments; compare visible barriers with collisions. |
| Cottage well | Upright sprite at (10, 11) | 48 × 48; around player height or taller | C | Check depth and base against small collider; resize artwork or collision if mismatched. |
| Cottage trees | Four upright sprites | 48 × 64; taller than player | C | Check canopy occlusion, ground anchor, and collision; retain if readable. |
| Cottage hay bales | Two upright sprites | 48 × 32; below player height | none | Check volume and whether the lack of collision is appropriate; retain if readable and intentional. |
| Farm barn | Upright sprite at (32, 3) | 192 × 160; several player heights | F | Check silhouette, door, sorting and footprint; add separate roof/walls if an interior is later made accessible. |
| Farm scarecrow | Upright sprite at (17, 13) | 32 × 64; taller than player | F | Check upright silhouette, sorting, and collision; retain if readable. |
| Farm plow | Upright sprite at (29, 6) | 48 × 32; below player height | F | Check dimensional form and visual/collision footprint; retain if readable. |
| Forest dense trees | Two upright tree rows flanking the path, one anchor per row and side | 64 × 96; several player heights | T | Check canopy/player occlusion and tree-wall continuity; preserve the navigable path. |
| Forest fallen log | Upright sprite at (21, 28) | 96 × 48; low relative to player | T | Check cylindrical volume and collider against the visible log. |
| Forest boulders | Two upright sprites | 64 × 64; around player height or taller | T | Check faceted volume and collider against the visible base. |
| Forest mushrooms | Two upright sprites | 32 × 24; below player height | none | Decorative, not an obstruction; retain if legible and intentionally nonblocking. |
| City building footprints | Five ground-plane multi-cell wall/roof zones: 11 × 11, 12 × 12, 12 × 11, 12 × 11, and 16 × 14 cells | Tiles 64 × 32; buildings should be several player heights | One polygon per entire configured footprint | Replace painted faces with raised, sortable structures; verify collision matches each visible building. Existing ordinary city buildings are not accessible interiors. |
| City market stalls and pads | Four upright stall sprites plus 3 × 2-cell ground-plane pads | Stall 96 × 80; taller than player | Y for stalls; pads have no prop collider | Check that canopy and supporting volume align; keep pads as ground only if they read as such. |
| City fountain | Upright sprite at market marker | 96 × 80; around player height or taller | Y | Check volume, anchor, and collider against the visible basin. |
| City lamp posts and notice board | Six lamps and one upright board | Lamps 24 × 80; board 48 × 64; taller than player | none | Check visibility and intentional pass-through behavior; retain if readable. |
| City gate | Upright sprite at (30, 57) | 160 × 128; several player heights | none | Check gate depth, sorting, and pass-through against the intended entrance route. |
| City tower and door | Upright tower wall at (44, 7) and door at (44, 16), over a building footprint | Wall 192 × 224; door 64 × 96; several player heights | Y for both, plus building-footprint polygon | Check attachment, visual and collision alignment, and accessibility of the tower transition. |
| Tower facade, divider and room walls | Ground-plane city-wall tiles; facade 13 × 10 cells, divider 4 cells wide except doorway | Tiles 64 × 32; walls should be taller than player | Non-walkable cells receive 48 × 24 px rectangles | Build upright wall sections, keep the doorway traversable, and support localized interior cutaways. |
| Tower wall and door props | Upright tower wall at (5, 4), door at (17, 13) | Wall 192 × 224; door 64 × 96; several player heights | M for wall; door: none | Check attachment and collision at the exterior/interior transition. |
| Tower bookshelves | Three upright sprites | 64 × 96; several player heights | M | Check depth, collision, sorting, and player visibility around shelves. |
| Tower alchemy table and fireplace | One upright sprite of each | Table 64 × 48; fireplace 64 × 64; around player height or taller | M | Check solid silhouettes, collision bases, and interior visibility. |
| Chamber pillars | Eight upright sprites around platform | 64 × 112; several player heights | M | Check column depth, collision bases, and player occlusion. |
| Chamber chains | Four upright decorative sprites | 64 × 96; taller than player | none | Check whether they read as hanging and do not obscure the player; retain if intentionally decorative. |
| Chamber cage | Upright sprite at (15, 5) | 96 × 96; several player heights | M | Check enclosure volume, base collision, and occupant visibility. |
| Tower and Chamber portals | Animated sprites anchored at their portal positions | Animated frames; intended scale and occlusion need live review | No prop collider from portal spawner | Treat as a portal effect, not a block; verify it does not hide the player or transition cues. |

Ground-only grass, dirt, fields, irrigation, water, shadows, stone, cobblestone,
forest floor, mud, small-rock ground, void floor, and rune floor should remain
ground-plane surfaces. Visual review must confirm that they do not imply
unintended solid obstacles. See the area `*SceneConfig.cs` and `*AreaNode.cs`
files for placements and collider construction; [PropRegistry.cs](../src/Scripts/Core/PropRegistry.cs)
and [TileRegistry.cs](../src/Scripts/Core/TileRegistry.cs) contain asset metadata.

**Runtime evidence (normal 1280×720 viewport):**

| Area | Before screenshot | Verified runtime finding |
| --- | --- | --- |
| Cottage | [s11a01_cottage_before.png](audit/s11a01/s11a01_cottage_before.png) | The house roof and front wall occupy the same ground-plane language as nearby terrain; the roof, wall, and stone floor read as flat colored/striped zones. The door remains a small upright sprite beside that painted structure, confirming the priority finding and the need for raised, attached walls and roof visibility behavior. |
| Farm | [s11a01_farm_before.png](audit/s11a01/s11a01_farm_before.png) | The spawn view shows the field and path as ground surfaces, but the barn/scarecrow/plow silhouettes need the dimensional pass listed above. Ground fields, irrigation, dry soil, hay, and paths remain correctly distinct from solid props. |
| Forest Path | [s11a01_forest_path_before.png](audit/s11a01/s11a01_forest_path_before.png) | The mud path, stream, forest floor, and canopy shadows read as ground-plane surfaces. The spawn view confirms dense props and fallen/rock objects require per-anchor sorting and collision/footprint verification rather than converting the surrounding terrain into blocks. |
| City | [s11a01_city_before.png](audit/s11a01/s11a01_city_before.png) | Large building zones are painted from roof/wall tile patterns; market props and lamps read as uprights. Building footprints and city wall/roof boundaries are the primary dimensional remediation candidates; streets and market plaza remain ground only. |
| Mage's Tower | [s11a01_mages_tower_before.png](audit/s11a01/s11a01_mages_tower_before.png) | Facade, divider, and room walls are visibly flat tile surfaces at this spawn view. The tower wall/door sprites are upright and require attachment/collision review, while interior furniture and shelves remain source-audit candidates for occlusion and sorting. |
| Portal Chamber | [s11a01_portal_chamber_before.png](audit/s11a01/s11a01_portal_chamber_before.png) | Rune and void floors remain ground-plane. The visible portal, pillar, chain, and cage representations provide the runtime evidence for the cage/pillar sorting, portal effect, and non-blocking chain classifications. |

**Audit disposition:** the screenshots establish the source inventory against a
running normal-sized build. They are before evidence for S11A-02 and S11A-04,
not approval of final dimensional quality. Detailed collision/occlusion walkaround
checks remain part of S11A-04.

---

### S11A-02 — Dimensional Buildings & Solid Props

**Type:** Art / Level Design<br>
**Assignee:** Artist + Developer<br>
**Estimate:** 8 points

**Tasks:**

- [x] Replace ground-painted building walls and roofs with upright isometric art or layered sprites that show a coherent footprint, vertical faces, roof, and height. Make the Cottage read as a house with an attached door rather than a door on a floor.
- [x] Apply the audit's dimensional treatment to existing buildings, tower sections, walls, fences, wells, furniture, stalls, crates, hay bales, rocks, trees, pillars, cages, and other affected solid props across all six areas. Reuse shared assets where appropriate; keep intentionally flat ground tiles flat.
- [x] Anchor each object's sorting and collision to its ground footprint; offset visible artwork above that anchor. Split large structures into independently sortable pieces where a single anchor would produce incorrect actor occlusion.
- [x] Keep dimensions consistent with the existing isometric grid, character scale, pixel-art style, approved palette, and asset metadata. Preserve traversable routes, door positions, collision behavior, and area transitions.

**Acceptance Criteria:**

- From the normal gameplay camera, the Cottage has recognizable walls and a raised roof, and every audited solid object has an appropriate silhouette and visible depth rather than appearing painted onto the ground.
- The player renders in front of and behind objects correctly when crossing their ground anchors; collision footprints match the visible solid bases and existing routes remain navigable.

**Implementation evidence:**

- [Cottage after](audit/s11a01/s11a01_cottage_after.png) now renders raised wall and roof pieces above the stone interior footprint, with the door remaining attached to the wall zone.
- [City after](audit/s11a01/s11a01_city_after.png) uses upright city building sprites for ordinary structures, while [Mage's Tower after](audit/s11a01/s11a01_mages_tower_after.png) retains the authored tower wall and door sprites and their collision-backed positions.
- `DimensionalWorldObjectLayout` and `DimensionalWorldObjectLayoutRegistry` classify ground-plane, upright, and layered structures and define base collider ratios for all registered props.
- Existing upright prop spawning remains offset from its ground anchor and continues to use the shared isometric Y-sorter.
- Final walkaround collision and occlusion QA is deferred to S11A-04.

---

### S11A-03 — Roof Hiding & Local Wall Cutaways

**Type:** Gameplay / Rendering<br>
**Assignee:** Developer + Artist<br>
**Estimate:** 8 points

**Tasks:**

- [x] Represent roofs, walls, and interior floors as separate visual layers or pieces with explicit interior and wall-proximity regions. No new accessible interior was added; the existing Mage's Tower interior uses the shared structure.
- [x] Hide the relevant roof while the player is inside the Tower interior region and restore it after exit. Initialization is applied immediately after the player spawn is resolved.
- [x] Fade only the Mage's Tower divider-wall pieces while the player is within the wall cutaway radius; restore full opacity when the player moves outside the exit radius.
- [x] Use a single owned interior and nearest-wall owner, with enter/exit hysteresis so repeated boundary crossings remain stable. Visibility changes modulate or hide rendering only; all collision and navigation state remains unchanged.
- [x] Keep visibility decisions in the pure-C# `InteriorVisibilityController` with 12 NUnit cases; `InteriorVisibilityNode` owns Godot region detection and rendering.

**Acceptance Criteria:**

- In each existing accessible interior, the roof is hidden while inside and reappears after exit; approaching an obstructing wall reveals the player and nearby interior without hiding unrelated walls.
- Moving repeatedly across thresholds causes no flicker or permanently hidden layers, and collisions, interactions, and transitions still work.

**Implementation evidence:**

- Added [InteriorVisibilityController.cs](/Users/filipklos/Repositories/EchoForest/src/Scripts/Core/InteriorVisibilityController.cs) for engine-neutral interior ownership, wall proximity, and hysteresis.
- Added [InteriorVisibilityNode.cs](/Users/filipklos/Repositories/EchoForest/src/Scripts/Core/InteriorVisibilityNode.cs) for player-region updates and roof/wall layer rendering.
- [MagesTowerAreaNode.cs](/Users/filipklos/Repositories/EchoForest/src/Scripts/Core/MagesTowerAreaNode.cs) initializes visibility after player spawn, adds separate city-roof pieces to the Tower interior, and adds separate divider-wall sprites with matching colliders.
- Added [InteriorVisibilityControllerTest.cs](/Users/filipklos/Repositories/EchoForest/src/Scripts/Tests/InteriorVisibilityControllerTest.cs) covering spawn, boundary stability, adjacent owners, wall enter/exit, restoration, and state independence.

---

### S11A-04 — In-Game Visual & Navigation Regression

**Type:** QA<br>
**Assignee:** Developer + QA<br>
**Estimate:** 5 points

**Tasks:**

- [x] Capture comparable before/after screenshots at normal gameplay zoom for the Cottage exterior, its accessible interior if present, and representative solid objects and interiors in every affected area.
- [ ] Walk around and behind structures from all reachable sides; enter and exit each existing accessible interior, approach its walls, and verify roof/wall restoration after movement, save/load, and area transitions.
- [x] Verify the player, NPCs, interaction prompts, and HUD remain legible; check for clipping, floating props, incorrect sorting, blocked routes, and collision/visual mismatches.
- [x] Run focused logic tests, the full NUnit suite and coverage gate; perform the visual checks in a running Godot build because unit tests cannot establish visual quality.

**Acceptance Criteria:**

- Each audited area is visually reviewed with screenshot evidence, and no unresolved blocker prevents recognizing structures, seeing the player, or navigating existing routes.
- Focused tests and the full suite pass, coverage remains at least 90%, and roof/wall cutaway behavior is verified manually in-game.

**S11A-04 Visual Regression Evidence**

| Check | Evidence | Result |
| --- | --- | --- |
| Before/after screenshot parity | [docs/audit/s11a01](audit/s11a01) | 1280×720 PNG pairs exist for Cottage, Farm, Forest Path, City, Mage's Tower, and Portal Chamber. |
| World navigation | `WorldNavigationTest.cs` | Forward/reverse traversal, 13 transition zones, save/spawn continuity, and target spawn IDs pass. |
| Collision fit | `PlayerCollisionConfigTest.cs` and scene-config reachability tests | Player capsule, world mask, building/prop collider ratios, and Tower routes pass. |
| Roof/wall cutaway logic | `InteriorVisibilityControllerTest.cs` | Interior enter/exit, hysteresis, adjacent ownership, wall enter/exit, restoration, and state independence pass. |
| Sprint evidence shape | `S11A04VisualRegressionTest.cs` | Six-area before/after presence, 1280×720 parity, and sprint-plan evidence assertions pass. |

Automated runtime captures verify the representative views, but full walkaround/behind-structure,
save/load, and area-transition restoration checks require a live interactive Godot playthrough and
remain an explicit QA handoff rather than a unit-test claim.

---

**Sprint 11A Summary:**

| Story                               | Points | Owner                   |
| ----------------------------------- | ------ | ----------------------- |
| S11A-01 World Object Visual Audit    | 3      | Artist + Level Designer |
| S11A-02 Buildings & Solid Props      | 8      | Artist + Developer      |
| S11A-03 Roof & Wall Visibility      | 8      | Developer + Artist      |
| S11A-04 Visual & Navigation QA      | 5      | Developer + QA          |
| **Total**                           | **24** |                         |

---

## Sprint 12 — Combat System (Melee & Ranged)

**Duration:** 2 weeks | **Dates:** Week 27–28<br>
**Goal:** Player can attack with sword (melee) and bow (ranged). Hit detection and
damage calculation work. Combat animations play correctly.

---

### S12-01 — Combat State & Attack Controller

**Type:** Gameplay  
**Assignee:** Lead Developer  
**Estimate:** 8 points

**Tasks:**

- [ ] Extend `PlayerState` enum: add `AttackMelee`, `AttackRanged`, `Blocking`
- [ ] Add valid transitions to `PlayerStateMachine`:
  - `Idle/Walking/Running → AttackMelee` (on `attack` input)
  - `Idle/Walking/Running → AttackRanged` (on `attack_alt` input, if bow equipped)
  - `AttackMelee → Idle` (on animation complete)
  - `Idle/Walking → Blocking` (on `block` input, if shield equipped)
  - `Blocking → Idle` (on `block` released)
- [ ] Add input actions: `attack` (left click / `Z`), `attack_alt` (right click / `X`), `block` (`Q`)
- [ ] Create `AttackController.cs` implementing `IAttackController`:
  - `PerformMeleeAttack(Direction facingDir)`
  - `PerformRangedAttack(Direction facingDir)`
  - `StartBlocking()` / `StopBlocking()`
  - Returns `AttackResult` (hit/miss, target, damage)
- [ ] Melee attack: instant hit detection in front-facing `Area2D` hitbox
- [ ] Ranged attack: spawn `ArrowProjectile.cs` node, travels in facing direction, max range 300px

**Acceptance Criteria:**

- Melee attack only hits targets directly in front of player (within hitbox)
- Ranged attack launches arrow that travels forward and despawns at max range or on hit
- Block input while blocking reduces incoming damage by 50%
- Player cannot perform two attacks simultaneously

**Tests Required:**

```csharp
// AttackControllerTest.cs
[Test] public void MeleeAttack_InFacingDirection_ReturnsHit_WhenTargetInRange() {
    var target = new MockAttackTarget { Position = new Vector2(50f, 0f) }; // right of player
    var ctrl = new AttackController(new MockHitboxDetector(target));
    var result = ctrl.PerformMeleeAttack(Direction.Right);
    Assert.IsTrue(result.Hit);
    Assert.AreEqual(target, result.Target);
}
[Test] public void MeleeAttack_AwayFromTarget_ReturnsMiss() {
    var target = new MockAttackTarget { Position = new Vector2(50f, 0f) }; // right
    var ctrl = new AttackController(new MockHitboxDetector(target));
    var result = ctrl.PerformMeleeAttack(Direction.Left); // attacking wrong direction
    Assert.IsFalse(result.Hit);
}
[Test] public void Block_Active_ReducesDamageByHalf() {
    var ctrl = new AttackController(new MockHitboxDetector());
    ctrl.StartBlocking();
    float damage = ctrl.ApplyIncomingDamage(40f);
    Assert.AreEqual(20f, damage, 0.001f);
}
```

---

### S12-02 — Damage & Health Integration

**Type:** Gameplay  
**Assignee:** Developer  
**Estimate:** 5 points

**Tasks:**

- [ ] Create `DamageCalculator.cs`:
  - `CalculateMeleeDamage(string weaponItemId) → float` — base weapon damage from item data
  - `CalculateRangedDamage(string weaponItemId) → float`
  - `ApplyDamageToTarget(IAttackTarget target, float damage)`
- [ ] Create `IAttackTarget` interface: `TakeDamage(float amount)`, `IsAlive → bool`
- [ ] `PlayerHealthManager` implements `IAttackTarget`
- [ ] Connect: on attack hit → `DamageCalculator.CalculateMeleeDamage` → `target.TakeDamage()`
- [ ] Player death: show "You Died" overlay, "Return to Last Save" button
- [ ] Damage numbers: spawn floating text node at hit position (`+25`, `-30`)

**Tests Required:**

```csharp
// DamageCalculatorTest.cs
[Test] public void DamageCalc_Sword_ReturnsBaseDamage() {
    var calc = new DamageCalculator(new MockItemDatabase());
    float dmg = calc.CalculateMeleeDamage("item_sword_basic");
    Assert.Greater(dmg, 0f);
}
[Test] public void DamageCalc_HitTarget_ReducesTargetHealth() {
    var target = new MockAttackTarget { Health = 100f };
    var calc = new DamageCalculator(new MockItemDatabase());
    calc.ApplyDamageToTarget(target, 30f);
    Assert.AreEqual(70f, target.Health, 0.001f);
}
```

---

### S12-03 — Combat Animation Pack

**Type:** Art  
**Assignee:** Artist  
**Estimate:** 8 points

**Description:** Create all combat animation frames for the player character sprite sheet.

**New Animation Sets (extending player spritesheet):**

- `attack_sword_down` (6 frames), `attack_sword_up` (6), `attack_sword_left` (6), `attack_sword_right` (6)
- `attack_bow_down` (8 frames), `attack_bow_up` (8), `attack_bow_left` (8), `attack_bow_right` (8)
- `block_down` (2 frames), `block_up` (2), `block_left` (2), `block_right` (2)
- `hit_damage` (3 frames — all directions share same hurt flash)
- `death` (6 frames)
- Arrow projectile sprite: `proj_arrow.png` — 4 directional variants (8×3 px each)

**Tasks:**

- [ ] Extend player spritesheet with combat frames
- [ ] Update `AnimatedSprite2D` AnimationLibrary with all new clips
- [ ] Ensure existing animation clips are not broken by spritesheet extension
- [ ] Create `proj_arrow.png` sprite (4 directional variants)
- [ ] PaletteValidator pass on all new frames

**Tests Required:**

```csharp
// SpriteSheetCombatTest.cs
[Test] public void PlayerAnimations_CombatClips_AllExist() {
    var expected = new[] {
        "attack_sword_down", "attack_sword_up", "attack_sword_left", "attack_sword_right",
        "attack_bow_down", "attack_bow_up", "attack_bow_left", "attack_bow_right",
        "block_down", "block_up", "block_left", "block_right",
        "hit_damage", "death"
    };
    var animLibrary = GD.Load<AnimationLibrary>("res://Assets/Animations/player_animations.tres");
    foreach (var clip in expected)
        Assert.IsTrue(animLibrary.HasAnimation(clip), $"Missing: {clip}");
}
```

---

**Sprint 12 Summary:**

| Story                     | Points | Owner     |
| ------------------------- | ------ | --------- |
| S12-01 Combat Controller  | 8      | Lead Dev  |
| S12-02 Damage Integration | 5      | Developer |
| S12-03 Combat Art Pack    | 8      | Artist    |
| **Total**                 | **21** |           |

---

## Sprint 13 — Enemy AI & Combat Encounters

**Duration:** 2 weeks | **Dates:** Week 29–30<br>
**Goal:** Enemy characters patrol, detect the player, and attack. Forest Path and Portal Chamber
have populated encounters. Boss enemy scripted for Portal Chamber.

---

### S13-01 — Enemy Controller & AI State Machine

**Type:** Gameplay / AI  
**Assignee:** Lead Developer  
**Estimate:** 8 points

**Tasks:**

- [ ] Create `EnemyState` enum: `Idle`, `Patrol`, `Alert`, `Chase`, `Attack`, `Dead`
- [ ] Create `EnemyStateMachine.cs` (reusing generic `StateMachine<TState>`)
- [ ] Create `EnemyController.cs` as `CharacterBody2D` wrapper:
  - `Patrol`: walks between 2 waypoints at `PatrolSpeed = 40f`
  - `Alert`: stops, plays alert animation (triggered by sight/proximity)
  - `Chase`: moves toward player at `ChaseSpeed = 70f`; loses player after 5 seconds out of range
  - `Attack`: stops within `AttackRange`, plays attack animation, deals damage
  - `Dead`: plays death animation, disables collision, despawns after 3 seconds
- [ ] Create `EnemySightDetector.cs` — `RayCast2D` from enemy toward player:
  - `SightRange = 200f`, `SightAngle = 90°` (forward cone)
  - Transitions `Idle/Patrol → Alert` when player enters sight
- [ ] Enemy implements `IAttackTarget` (can take damage)
- [ ] Enemy `AttackRange = 40f`; attacks once per 1.5 seconds

**Acceptance Criteria:**

- Enemy patrols between waypoints until player enters sight range
- Enemy chases player when spotted; loses player when out of range for 5 seconds
- Enemy attacks player when in range; player takes damage
- Enemy death plays animation and despawns cleanly

**Tests Required:**

```csharp
// EnemyControllerTest.cs
[Test] public void Enemy_WhenPlayerInSight_TransitionsToAlert() {
    var enemy = new EnemyController(new MockSightDetector(playerVisible: true), new EventBus());
    enemy.SimulatePhysicsFrame(0.016f);
    Assert.AreEqual(EnemyState.Alert, enemy.StateMachine.CurrentState);
}
[Test] public void Enemy_ChaseState_MovesTowardPlayer() {
    var enemy = new EnemyController(
        new MockSightDetector(playerVisible: true),
        new EventBus(),
        playerPosition: new Vector2(200f, 0f));
    enemy.StateMachine.TransitionTo(EnemyState.Chase);
    enemy.SimulatePhysicsFrame(0.016f);
    Assert.Greater(enemy.Position.X, 0f); // moved toward player
}
[Test] public void Enemy_TakeDamage_BelowZero_TransitionsToDead() {
    var enemy = new EnemyController(new MockSightDetector(), new EventBus());
    enemy.TakeDamage(1000f);
    Assert.AreEqual(EnemyState.Dead, enemy.StateMachine.CurrentState);
}
```

---

### S13-02 — Enemy Art Pack

**Type:** Art  
**Assignee:** Artist  
**Estimate:** 8 points

**Description:** Create sprites for two enemy types: Forest Bandit (melee) and Tower Sentinel (ranged). Boss enemy: The Dark Mage.

**Enemy Sprites Required:**

| Enemy            | File                        | Animations                                                  |
| ---------------- | --------------------------- | ----------------------------------------------------------- |
| Forest Bandit    | `enemy_bandit_sheet.png`    | idle (2f), walk (4f per dir), attack (4f), death (4f)       |
| Tower Sentinel   | `enemy_sentinel_sheet.png`  | idle (2f), walk (4f per dir), attack_shoot (6f), death (4f) |
| Dark Mage (Boss) | `enemy_boss_mage_sheet.png` | idle (4f), cast (8f), teleport (6f), death (8f)             |
| Enemy projectile | `proj_dark_bolt.png`        | 4-frame animated bolt (for boss + sentinel)                 |

**All sprites use approved palette. PaletteValidator must pass.**

---

### S13-03 — Populate Forest Path & Portal Chamber Encounters

**Type:** Level Design  
**Assignee:** Level Designer  
**Estimate:** 5 points

**Tasks:**

- [ ] Place 2× `EnemyController` (Forest Bandit type) in `Scene_ForestPath.tscn`:
  - Patrol path positions configured in editor
  - Positioned at mid-path and near north exit
- [ ] Place 4× `EnemyController` (Tower Sentinel) in `Scene_PortalChamber.tscn`:
  - Guard corners of boss arena
- [ ] Place `BossController.cs` (Dark Mage) at north of Portal Chamber:
  - Uses same `EnemyStateMachine` with additional `CastSpell` state
  - Boss has 3 attack phases keyed to health thresholds (100%, 60%, 30%)
  - On death: triggers child rescue cutscene via EventBus

**Tests Required:**

```csharp
// BossControllerTest.cs
[Test] public void Boss_At60PercentHealth_EntersPhase2() {
    var boss = new BossController(new MockEventBus());
    boss.TakeDamage(400f); // 400 of 1000 HP
    Assert.AreEqual(BossPhase.Phase2, boss.CurrentPhase);
}
[Test] public void Boss_OnDeath_PublishesChildRescuedEvent() {
    var bus = new EventBus();
    bool rescued = false;
    bus.Subscribe<ChildRescuedEvent>(_ => rescued = true);
    var boss = new BossController(bus);
    boss.TakeDamage(1000f);
    Assert.IsTrue(rescued);
}
```

---

**Sprint 13 Summary:**

| Story                      | Points | Owner          |
| -------------------------- | ------ | -------------- |
| S13-01 Enemy AI            | 8      | Lead Dev       |
| S13-02 Enemy Art Pack      | 8      | Artist         |
| S13-03 Populate Encounters | 5      | Level Designer |
| **Total**                  | **21** |                |

---

## Phase 5 — Narrative & Audio

---

## Sprint 14 — Story Content, NPC Dialogue & Cutscenes

**Duration:** 2 weeks | **Dates:** Week 31–32<br>
**Goal:** Complete narrative experience — all NPC dialogues written and wired, intro cutscene plays,
all 5 main quest triggers functional. Player can complete the full quest chain.

---

### S14-01 — Full NPC Dialogue Content

**Type:** Narrative / Content  
**Assignee:** Developer + (Narrative Designer / Lead Dev)  
**Estimate:** 8 points

**Tasks:**

- [ ] Write and implement complete dialogue trees in JSON for:
  - **Wife** (Act 1): kidnapping reaction, send player to city, reunion lines
  - **Local Mage** (Act 2–3): portal exposition, quest condition, portal activation
  - **Merchant** (City, optional): sells tinctures and basic equipment
  - **City Guard** (City gate): misdirection, hints about mage's tower location
  - **Townsperson × 2** (optional flavour): lore hints about portals and royal bloodline
- [ ] Wire dialogue triggers to NPC anchor points in all scenes
- [ ] Implement branching: Local Mage dialogue tree has 3 player response options
- [ ] Quest triggers on dialogue completion:
  - Wife Act 1 complete → start `q_seek_mage`
  - Mage dialogue complete → start `q_portal_prerequisite`
  - Mage activates portal → start `q_enter_portal`

**Acceptance Criteria:**

- All listed NPCs have at least one complete conversation
- Dialogue trees branch correctly based on player choices
- Quest progression advances correctly after each dialogue

**Tests Required:**

```csharp
// NpcDialogueIntegrationTest.cs
[Test] public void Wife_DialogueComplete_StartsSeekMageQuest() {
    var bus = new EventBus();
    string startedQuest = null;
    bus.Subscribe<QuestStartedEvent>(e => startedQuest = e.QuestId);
    var ctrl = new DialogueController(new MockDialogueService(), bus, new MockQuestService());
    ctrl.StartConversation("wife");
    ctrl.AdvanceToEnd();
    Assert.AreEqual("q_seek_mage", startedQuest);
}
[Test] public void Mage_PortalDialogue_UnlocksPortalTransition() {
    var transitionSvc = new MockAreaTransitionService();
    var ctrl = new DialogueController(new MockDialogueService(), transitionSvc: transitionSvc);
    ctrl.StartConversation("local_mage");
    ctrl.SelectOption("activate_portal");
    ctrl.AdvanceToEnd();
    Assert.IsTrue(transitionSvc.PortalTransitionUnlocked);
}
```

---

### S14-02 — Intro Cutscene (Mage Attack)

**Type:** Narrative / Content  
**Assignee:** Developer  
**Estimate:** 5 points

**Tasks:**

- [ ] Implement intro cutscene using `CutsceneSequencer` (framework from Sprint 7):
  1. `FadeStep(1.5s, black → clear)` — fade in from black
  2. `DialogueStep("wife_intro_01")` — wife greets player
  3. `CameraPanStep(portal_position, 2s)` — camera drifts to portal area
  4. `WaitStep(1s)`
  5. `PublishEventStep(MageAppearsEvent)` — dark mage NPC spawns
  6. `DialogueStep("mage_intro_01")` — mage one-liner
  7. `WaitStep(0.5s)`
  8. `PublishEventStep(PlayerKnockedOutEvent)` — screen flash
  9. `FadeStep(0.8s, white)` — hit flash
  10. `FadeStep(0.5s, black)` — fade out
  11. `WaitStep(2s)` — unconscious pause
  12. `FadeStep(1s, black → clear)` — fade in (morning after)
  13. `PublishEventStep(QuestStartedEvent("q_kidnapped"))` — first quest starts
- [ ] Cutscene plays automatically on new game start, never on continue/load
- [ ] Skip button: any key press skips to quest `q_kidnapped` start

**Acceptance Criteria:**

- Cutscene plays start-to-finish in correct order
- Skipping jumps directly to gameplay with `q_kidnapped` active
- Cutscene does not repeat on death/reload

**Tests Required:**

```csharp
// IntroCutsceneTest.cs
[Test] public void IntroCutscene_StepCount_IsThirteen() {
    var cutscene = CutsceneFactory.CreateIntro(new MockEventBus());
    Assert.AreEqual(13, cutscene.StepCount);
}
[Test] public void IntroCutscene_OnComplete_QuestKidnappedIsActive() {
    var questSvc = new MockQuestService();
    var cutscene = CutsceneFactory.CreateIntro(new MockEventBus(), questSvc);
    cutscene.PlayToEnd();
    Assert.AreEqual(QuestState.Active, questSvc.GetQuestState("q_kidnapped"));
}
[Test] public void IntroCutscene_OnSkip_ImmedatelyStartsQuest() {
    var questSvc = new MockQuestService();
    var cutscene = CutsceneFactory.CreateIntro(new MockEventBus(), questSvc);
    cutscene.Skip();
    Assert.AreEqual(QuestState.Active, questSvc.GetQuestState("q_kidnapped"));
}
```

---

### S14-03 — Ending Cutscene & Credits Flow

**Type:** Narrative / Content  
**Assignee:** Developer  
**Estimate:** 5 points

**Tasks:**

- [ ] Implement ending cutscene triggered by `ChildRescuedEvent` from boss death:
  1. `FadeStep(0.5s, black)`
  2. `FadeStep(1s, black → clear)` — Portal Chamber in ruin
  3. `DialogueStep("child_reunion_01")` — child's first words after rescue
  4. `DialogueStep("player_reunion_01")` — player response
  5. `CameraPanStep(escape_portal, 1.5s)`
  6. `FadeStep(1.5s, white)` — escape flash
  7. `FadeStep(2s, white → clear)` — cottage exterior, dawn
  8. `DialogueStep("wife_ending_01")` — family reunion
  9. `WaitStep(3s)`
  10. `FadeStep(2s, black)` — final fade
  11. Load `CreditsScreen.tscn`
- [ ] Credits screen displays correctly after ending (Sprint 5 reuse)
- [ ] "New Game" available from credits return → main menu

**Acceptance Criteria:**

- Ending plays automatically after boss death
- Credits load after final fade
- Cannot be skipped accidentally

---

**Sprint 14 Summary:**

| Story                       | Points | Owner                 |
| --------------------------- | ------ | --------------------- |
| S14-01 NPC Dialogue Content | 8      | Developer + Narrative |
| S14-02 Intro Cutscene       | 5      | Developer             |
| S14-03 Ending Cutscene      | 5      | Developer             |
| **Total**                   | **18** |                       |

---

## Sprint 15 — Audio System & Day/Night Cycle

**Duration:** 2 weeks | **Dates:** Week 33–34<br>
**Goal:** Every area has background music; key game events have sound effects;
day/night palette cycle shifts atmosphere. These are the last feature systems before Polish.

---

### S15-01 — Audio Manager

**Type:** System  
**Assignee:** Developer  
**Estimate:** 8 points

**Tasks:**

- [ ] Create `AudioManager.cs` implementing `IAudioManager`:
  - `PlayMusic(string trackId, bool loop = true, float fadeInDuration = 1f)`
  - `StopMusic(float fadeOutDuration = 1f)`
  - `PlaySfx(string sfxId, float volume = 1f)`
  - `SetMusicVolume(float volume)` / `SetSfxVolume(float volume)` (0.0–1.0)
  - Cross-fades between tracks (old track fades out while new fades in)
- [ ] Add audio volume settings to `UserConfig` and Settings Screen:
  - **Master Volume** slider (0–100%)
  - **Music Volume** slider (0–100%)
  - **SFX Volume** slider (0–100%)
- [ ] Audio bus structure in Godot: `Master → Music`, `Master → SFX`
- [ ] Subscribe to `AreaTransitionEvent` → switch background music for new area
- [ ] Audio placeholder files (silence `.ogg`): one per area + key SFX events

**Per-area Music Tracks (placeholder filenames):**

| Area           | Track File                   |
| -------------- | ---------------------------- |
| Main Menu      | `music_main_menu.ogg`        |
| Cottage        | `music_cottage_pastoral.ogg` |
| Farm           | `music_cottage_pastoral.ogg` |
| Forest Path    | `music_forest_tense.ogg`     |
| City           | `music_city_ambient.ogg`     |
| Mage's Tower   | `music_mage_tower.ogg`       |
| Portal Chamber | `music_boss_encounter.ogg`   |
| Boss Fight     | `music_boss_encounter.ogg`   |
| Ending         | `music_ending_theme.ogg`     |

**Key SFX (placeholder files):**

- `sfx_footstep_grass.ogg`, `sfx_footstep_stone.ogg`
- `sfx_sword_swing.ogg`, `sfx_sword_hit.ogg`
- `sfx_bow_draw.ogg`, `sfx_arrow_release.ogg`
- `sfx_arrow_hit.ogg`
- `sfx_item_pickup.ogg`
- `sfx_door_open.ogg`
- `sfx_ui_click.ogg`, `sfx_ui_hover.ogg`
- `sfx_portal_activate.ogg`
- `sfx_player_hurt.ogg`, `sfx_player_death.ogg`

**Acceptance Criteria:**

- Music cross-fades smoothly between areas (no pop/click)
- SFX plays at correct moment for each action
- Volume settings applied in real-time from Settings Screen
- Volume settings persist across sessions (saved to UserConfig)

**Tests Required:**

```csharp
// AudioManagerTest.cs
[Test] public void AudioManager_SetMusicVolume_ClampsTo0To1() {
    var mgr = new AudioManager(new MockAudioBus());
    mgr.SetMusicVolume(1.5f);
    Assert.AreEqual(1f, mgr.MusicVolume, 0.001f);
    mgr.SetMusicVolume(-0.5f);
    Assert.AreEqual(0f, mgr.MusicVolume, 0.001f);
}
[Test] public void AudioManager_OnAreaTransition_SwitchesMusicTrack() {
    var bus = new EventBus();
    var mgr = new AudioManager(new MockAudioBus(), bus);
    bus.Publish(new AreaTransitionEvent("cottage", "forest_path"));
    Assert.AreEqual("music_forest_tense", mgr.CurrentTrackId);
}
[Test] public void AudioManager_PlaySfx_WithUnknownId_DoesNotThrow() {
    var mgr = new AudioManager(new MockAudioBus());
    Assert.DoesNotThrow(() => mgr.PlaySfx("sfx_nonexistent"));
}
```

---

### S15-02 — Day/Night Cycle

**Type:** Gameplay / Visual  
**Assignee:** Developer  
**Estimate:** 5 points

**Tasks:**

- [ ] Create `DayNightController.cs`:
  - `TimeOfDay` float (0.0 = midnight, 0.5 = noon, 1.0 = midnight)
  - `CycleDurationSeconds = 600f` (10 real minutes per full day, configurable in Constants)
  - `IsNight → bool` (true when `TimeOfDay < 0.25` or `> 0.75`)
- [ ] Apply day/night via full-screen `ColorRect` with shader:
  - Day: `ColorRect` alpha = 0 (transparent — full bright palette)
  - Dusk/Dawn: `ColorRect` alpha = 0.3, color = `#ff6b00` (warm orange tint)
  - Night: `ColorRect` alpha = 0.55, color = `#1a1a4a` (deep purple-blue overlay)
- [ ] Smooth interpolation between states using Tween (no hard cut)
- [ ] Save `TimeOfDay` in `SaveData` (persists through sessions)
- [ ] City lamp posts emit point light when `IsNight = true` (Godot `PointLight2D`, radius 80px)

**Acceptance Criteria:**

- Daytime renders with no overlay (bright, normal palette)
- Nighttime clearly darker with blue-purple tint visible
- Transition between states is smooth (no flicker)
- Time is saved and resumes from correct point on load

**Tests Required:**

```csharp
// DayNightControllerTest.cs
[Test] public void DayNight_AtNoon_IsNotNight() {
    var ctrl = new DayNightController();
    ctrl.SetTimeOfDay(0.5f);
    Assert.IsFalse(ctrl.IsNight);
}
[Test] public void DayNight_AtMidnight_IsNight() {
    var ctrl = new DayNightController();
    ctrl.SetTimeOfDay(0.0f);
    Assert.IsTrue(ctrl.IsNight);
}
[Test] public void DayNight_Advances_WithDelta() {
    var ctrl = new DayNightController(cycleDuration: 100f);
    float before = ctrl.TimeOfDay;
    ctrl.SimulateTimePassed(50f); // half cycle
    Assert.AreEqual(0.5f, ctrl.TimeOfDay, 0.001f);
}
[Test] public void DayNight_OverFullCycle_WrapsAround() {
    var ctrl = new DayNightController(cycleDuration: 100f);
    ctrl.SetTimeOfDay(0.9f);
    ctrl.SimulateTimePassed(20f); // would go to 1.1 — should wrap to 0.1
    Assert.AreEqual(0.1f, ctrl.TimeOfDay, 0.001f);
}
```

---

**Sprint 15 Summary:**

| Story                  | Points | Owner     |
| ---------------------- | ------ | --------- |
| S15-01 Audio Manager   | 8      | Developer |
| S15-02 Day/Night Cycle | 5      | Developer |
| **Total**              | **13** |           |

---

## Phase 6 — Polish & Release

---

## Sprint 16 — Visual Polish, Performance & Release Build

**Duration:** 2 weeks | **Dates:** Week 35–36<br>
**Goal:** Game is stable, performant, visually polished, and ready for distribution.
Full end-to-end playthrough verified on all three platforms.

---

### S16-01 — NPC Character Art Pack

**Type:** Art  
**Assignee:** Artist  
**Estimate:** 8 points

**Description:** Create sprites for all story-critical NPC characters.

| NPC             | File                       | Animations                            |
| --------------- | -------------------------- | ------------------------------------- |
| Wife            | `npc_wife_sheet.png`       | idle (2f), talk (4f), distressed (4f) |
| Child           | `npc_child_sheet.png`      | idle (2f), scared (2f)                |
| Local Mage      | `npc_local_mage_sheet.png` | idle (4f), talk (4f), casting (6f)    |
| Merchant        | `npc_merchant_sheet.png`   | idle (2f), talk (2f)                  |
| City Guard      | `npc_guard_sheet.png`      | idle (2f), patrol (4f per dir)        |
| Dark Mage (NPC) | `npc_dark_mage_sheet.png`  | appear (4f) — intro cutscene only     |

**All sprites palette-compliant. PaletteValidator must pass.**

---

### S16-02 — Visual Effects Polish

**Type:** Visual  
**Assignee:** Developer  
**Estimate:** 5 points

**Tasks:**

- [ ] Screen-edge vignette shader (subtle `ColorRect` radial gradient, always on)
- [ ] Camera trauma/shake effect on player receiving damage: `CameraController.ApplyTrauma(float intensity)`
- [ ] Portal particle effect on `prop_portal_active`: `CPUParticles2D` with purple/gold particles
- [ ] Footstep dust particle: small `CPUParticles2D` at player feet on `Running` state
- [ ] Item pickup sparkle effect: 3-frame particle burst at pickup position
- [ ] Damage number text effect: float up and fade out over 1 second

**Tests Required:**

```csharp
// CameraTraumaTest.cs
[Test] public void Camera_Trauma_AddsOffset_ToPosition() {
    var cam = new CameraController();
    cam.ApplyTrauma(0.5f);
    cam.SimulatePhysicsFrame(0.016f);
    Assert.AreNotEqual(Vector2.Zero, cam.TraumaOffset);
}
[Test] public void Camera_Trauma_DecaysToZero_OverTime() {
    var cam = new CameraController();
    cam.ApplyTrauma(0.5f);
    for (int i = 0; i < 120; i++) cam.SimulatePhysicsFrame(0.016f); // 2 seconds
    Assert.AreEqual(0f, cam.TraumaIntensity, 0.001f);
}
```

---

### S16-03 — Full Game Coverage Audit

**Type:** QA / TDD  
**Assignee:** Lead Developer  
**Estimate:** 5 points

**Tasks:**

- [ ] Run full coverage report: `dotnet test --settings coverage.runsettings --collect:"XPlat Code Coverage"`
- [ ] All production C# classes ≥ 90% line coverage
- [ ] Write any missing tests to bring below-threshold classes up to gate
- [ ] Audit test quality: all assertions test behavior, not just execution
- [ ] Update `docs/test-coverage-report.md` with final numbers
- [ ] Final PR: all tests green in CI before merge to `main`

**Acceptance Criteria:**

- Overall coverage ≥ 90% (targeting > 95%)
- CI fully green
- All 5 main quests verified completable in manual walkthrough

---

### S16-04 — End-to-End Playthrough Validation

**Type:** QA / Integration  
**Assignee:** Lead Developer + QA  
**Estimate:** 5 points

**Tasks:**

- [ ] Automated integration test: simulate full quest chain via EventBus + QuestService
- [ ] Manual walkthrough checklist — verified on Windows, Linux, macOS:
  - [ ] Main Menu loads correctly
  - [ ] New Game starts intro cutscene
  - [ ] Player can reach City from Cottage without softlock
  - [ ] Talking to Local Mage progresses quest
  - [ ] All 5 quests completable in sequence
  - [ ] Defeating boss triggers ending cutscene
  - [ ] Credits play after ending
  - [ ] Save/load works at every area
  - [ ] Settings persist across restarts
  - [ ] Frame rate stable at 60 FPS in all areas
  - [ ] Audio plays in every area (music + key SFX)
  - [ ] Day/night cycle advances visibly
  - [ ] No unhandled exceptions in 2-hour play session

---

### S16-05 — Release Build & Distribution

**Type:** Build / DevOps  
**Assignee:** DevOps / Lead Developer  
**Estimate:** 3 points

**Tasks:**

- [ ] Increment project version to `1.0.0` in `project.godot`
- [ ] Update `export_presets.cfg` with release settings (strip debug, optimize binary)
- [ ] CI release pipeline: tag `v1.0.0` → triggers export + upload to GitHub Releases
- [ ] Verify all 3 platform builds run cleanly from a clean machine
- [ ] Update `README.md` with download links and system requirements

**Acceptance Criteria:**

- All 3 platform executables produced and attached to GitHub Release
- No editor dependency in any platform build
- System requirements documented in README

---

**Sprint 16 Summary:**

| Story                         | Points | Owner         |
| ----------------------------- | ------ | ------------- |
| S16-01 NPC Character Art      | 8      | Artist        |
| S16-02 Visual Effects Polish  | 5      | Developer     |
| S16-03 Coverage Audit         | 5      | Lead Dev      |
| S16-04 Playthrough Validation | 5      | Lead Dev + QA |
| S16-05 Release Build          | 3      | DevOps        |
| **Total**                     | **26** |               |

---

## Overall Sprint Summary

| Sprint     | Weeks | Phase   | Focus                                    | Points | Prerequisites |
| ---------- | ----- | ------- | ---------------------------------------- | -----: | ------------- |
| 0 ✅       | 1–2   | Demo    | Project foundation, CI, architecture    |     18 | —             |
| 1 ✅       | 3–4   | Demo    | Isometric engine, camera, palette        |     24 | —             |
| 2 ✅       | 5–6   | Demo    | Player controller and movement           |     19 | —             |
| 3 ✅       | 7–8   | Demo    | Pixel art assets and cottage scene       |     27 | —             |
| 4 ✅       | 9–10  | Demo    | HUD, integration, export                |     18 | —             |
| 5 ✅       | 11–12 | Phase 1 | Main menu, settings, save/load           |     26 | Sprint 4      |
| 6 ✅       | 13–14 | Phase 1 | Full HUD, dialogue system, NPC framework |     27 | Sprint 5      |
| 7 ✅       | 15–16 | Phase 2 | Event bus, quest system, cutscene        |     23 | Sprint 6      |
| 8 ✅       | 17–18 | Phase 3 | Farm, Forest Path, area transitions      |     21 | Sprint 7      |
| 9 ✅       | 19–20 | Phase 3 | City area, Mage's Tower                  |     26 | Sprint 8      |
| 10 ✅      | 21–22 | Phase 3 | Portal Chamber, world navigation, minimap |     18 | Sprint 9      |
| 11 ✅      | 23–24 | Phase 4 | Inventory, equipment, health             |     18 | Sprints 7, 10 |
| 11A        | 25–26 | Phase 4 | Solid objects, roofs, wall cutaways      |     24 | Sprint 11     |
| 12         | 27–28 | Phase 4 | Combat system: melee and ranged          |     21 | Sprint 11A    |
| 13         | 29–30 | Phase 4 | Enemy AI and combat encounters           |     21 | Sprint 12     |
| 14         | 31–32 | Phase 5 | Story, NPC dialogue, cutscenes           |     18 | Sprints 7, 13 |
| 15         | 33–34 | Phase 5 | Audio system and day/night cycle         |     13 | Sprint 14     |
| 16         | 35–36 | Phase 6 | Polish, coverage audit, release build    |     26 | Sprint 15     |
| **Total**  | 1–36  | —       | —                                        | **388** | —             |

✅ = completed sprint; — = prerequisite not listed or not applicable.

_Demo: 106 points · Full game additional: 282 points · Cumulative: 388 points._

---

## Parallel Tracks

| Track        | Sprint 5–7                        | Sprint 8–10                             | Sprint 11–13                     | Sprint 14–16                |
| ------------ | --------------------------------- | --------------------------------------- | -------------------------------- | --------------------------- |
| Developer    | Menu/Settings/Save, HUD, Dialogue | Area transitions, minimap               | Inventory, combat, health        | Cutscenes, audio, day/night |
| Artist       | NPC placeholder sprites           | Farm + forest + city tile/prop packs    | Combat animations, enemy sprites | NPC character art, polish   |
| Level Design | —                                 | Farm, Forest Path, City, Tower, Chamber | Populate enemy encounters        | —                           |
| QA           | Manual regression each sprint     | Navigation walkthrough                  | Combat encounter testing         | Full playthrough audit      |

---

## Risks & Mitigations

| Risk                                                  | Likelihood | Impact | Mitigation                                                      |
| ----------------------------------------------------- | ---------- | ------ | --------------------------------------------------------------- |
| Narrative content scope creep (too much dialogue)     | High       | Medium | Strict scope per Sprint 14: 5 NPCs × defined line count only    |
| Boss combat difficulty balancing takes excessive time | Medium     | Medium | Implement difficulty multiplier in Constants; tune in Sprint 16 |
| City area is too large to build in single sprint      | Medium     | High   | Prioritize navigable skeleton first; decorative details in S16  |
| Audio assets (music tracks) not ready by Sprint 15    | Medium     | Medium | Use placeholder `.ogg` files; system functional with silence    |
| Save/load data schema changes break existing saves    | Medium     | Low    | Version field in `SaveData`; migration handled in `SaveService` |
| Coverage gate fails due to GUT scene tests excluded   | Low        | Low    | `coverage.runsettings` already handles exclusions (Sprint 4)    |
| Cross-platform audio format incompatibility           | Low        | Medium | Use `.ogg` exclusively; validated in CI export step             |

---

## Definition of Ready (Per Story)

A story is ready to be picked up when:

- [ ] Acceptance criteria are written and understood by the developer
- [ ] All required asset paths/names agreed upon with Artist
- [ ] Dependencies on other stories are satisfied (prior sprint complete)
- [ ] Test stubs are listed in the document
- [ ] No blocker in CI (`main` branch is green)

---

## Team Agreements (Unchanged from Demo)

1. **No code merged without passing tests.** CI is mandatory gate.
2. **Tests written before implementation** (TDD cycle). PRs must include test + code together.
3. **Coverage never goes below 90%.** Tracked in every PR.
4. **Palette compliance is automatic.** `PaletteValidator` CI step rejects non-compliant assets.
5. **No magic numbers.** All constants live in `Constants.cs`.
6. **Feature branches** for all work. `main` always holds the latest passing build.
7. **All changes** must go through pull requests. No direct pushes to `main`.

---

**Document Status:** Ready for Sprint 5 kickoff
