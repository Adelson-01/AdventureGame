# Requirement Traceability Matrix (RTM)

Lessons 01–09 — Dungeon, Commands, Lamp, Doors, Levers, Goblins and Specialized Item Use.
Lesson 01 completion/push was reported by the student. Lesson 02 build and 32/32 tests were observed; completion/push was reported by the student. Lesson 03 completion/push was reported by the student. Lesson 04 completion/push was reported. Lesson 05 completion/push was reported. Lesson 06 completion/push was reported. Lesson 07 completion/push was reported. Lesson 08 completion/push was reported. Lesson 09 verification is pending. Update IMPLEMENTED—UNVERIFIED rows to VERIFIED after checking build, tests and relevant manual scenarios. Keep PARTIAL rows partial until the full requirement is met.

| Requirement ID | Status | Evidence (Component, Artifact, Source File) | Notes |
|---|---|---|---|
| AGB-FR-001 | IMPLEMENTED—UNVERIFIED | Workshop, validated reciprocal `Room.Connect`, inherited `TryMove`; Initial-null, reciprocal-identity, before/after GO, and post-interaction Door travel checks (expected) | Connection creation is delegated to Room; existing movement and Door checks remain. |
| AGB-FR-002 | IMPLEMENTED—UNVERIFIED | Guarded `ShowRoom(Player)` with Lever status; Visible Storage and inherited dark Archive checks (expected) | Every local Lever appears only through visible-room formatting. |
| AGB-FR-003 | IMPLEMENTED—UNVERIFIED | Door-aware, Goblin-aware `Player.TryMove`; Blocked location and direction; post-retreat NORTH assertions (expected) | Current lesson's movement slice only. |
| AGB-FR-004 | IMPLEMENTED—UNVERIFIED | Door-aware, Goblin-aware `Player.TryMove`; Blocked location and direction; post-retreat NORTH assertions (expected) | Current lesson's movement slice only. |
| AGB-FR-005 | IMPLEMENTED—UNVERIFIED | Guarded room display; existing command-start Grue logic; Player-based dark-room display and Grue regression tests (expected) | Creature details remain concealed without illumination. |
| AGB-FR-006 | IMPLEMENTED—UNVERIFIED | Existing Grue check, Lamp exception, Lamp override; Dark unsafe USE and Lamp toggle regressions (expected) | Grue evaluation remains before normal use. |
| AGB-FR-007 | IMPLEMENTED—UNVERIFIED | Existing Grue check, Lamp exception, Lamp override; Dark unsafe USE and Lamp toggle regressions (expected) | Grue evaluation remains before normal use. |
| AGB-FR-008 | IMPLEMENTED—UNVERIFIED | Inherited transfer methods and one *Lamp* instance; Reference‑identity tests and TAKE/DROP scenarios (expected) | Transfers preserve *Lamp* identity and switch state. |
| AGB-FR-009 | IMPLEMENTED—UNVERIFIED | Room placements and Player TAKE/DROP/consumption; Potion identity and Weapon retention assertions (expected) | Consumed Potion leaves inventory; ordinary transfers remain. |
| AGB-FR-010 | IMPLEMENTED—UNVERIFIED | Room placements and Player TAKE/DROP/consumption; Potion identity and Weapon retention assertions (expected) | Consumed Potion leaves inventory; ordinary transfers remain. |
| AGB-FR-011 | IMPLEMENTED—UNVERIFIED | Room placements and Player TAKE/DROP/consumption; Potion identity and Weapon retention assertions (expected) | Consumed Potion leaves inventory; ordinary transfers remain. |
| AGB-FR-012 | IMPLEMENTED—UNVERIFIED | `Item.TryUse`, `UseCommand.Execute`, Player inventory selection; Virtual-use and command scenarios (expected) | A well-formed USE delegates to the selected carried Item. |
| AGB-FR-013 | IMPLEMENTED—UNVERIFIED | Lamp, Potion, and Weapon overrides; Player recovery; Lamp, healthy/wounded Potion, and Weapon tests (expected) | Healing consumes Potion only on success. |
| AGB-FR-014 | PARTIAL | `Door.IsLocked`, `Door.IsOpen`, guarded `TryOpen`; Locked-door direct tests and manual attempt (expected) | Locked Door implemented; the required treasure chest is not yet present. |
| AGB-FR-015 | PARTIAL | Compatible Item reference, `Door.TryOpen`, `OpenCommand`; Exact-key and non-consumption test; play path (expected) | Door slice supports inventory checking and unlocking; the final chest is not yet implemented. |
| AGB-FR-016 | PARTIAL | Unlocked and repeated Door opening; Unlocked-door and repeated-OPEN assertions (expected) | Door slice implemented; other openable objects are not yet built. |
| AGB-FR-017 | IMPLEMENTED—UNVERIFIED | Lever, `Room.PlaceLever`, `InteractCommand`; Direct state tests and console activation/repetition scenarios (expected) | The Lever slice enables a previously unavailable passage; other interactive objects remain outside this lesson. |
| AGB-FR-018 | PARTIAL | `Room.Goblins`, `PlaceGoblin`, Workshop Goblin; Placement, unplaced direct-call, and visibility tests (expected) | Current slice stores Goblins; broader creature variety remains. |
| AGB-FR-019 | PARTIAL | `Goblin.GuardedDirection`, `FindGuard`; Registered, unplaced, remote, and unguarded cases (expected) | Grue remains distinct; Goblin removal follows with Weapon. |
| AGB-FR-020 | IMPLEMENTED—UNVERIFIED | `Weapon.TryUse`, `Room.RemoveGoblin`, existing `FindGuard`, `Player.TryMove`; Defeat, remote target, and post-defeat movement cases (expected) | The previously guarded exit becomes passable. |
| AGB-FR-021 | NOT STARTED | — | Later lessons. |
| AGB-FR-022 | NOT STARTED | — | Later lessons. |
| AGB-FR-023 | NOT STARTED | — | Later lessons. |
| AGB-FR-024 | IMPLEMENTED—UNVERIFIED | `Player.IsDefeated`, Program post-command termination; Fatal console test and inherited Grue tests (expected) | Fatal Goblin path and existing Grue path end play. |
| AGB-FR-025 | IMPLEMENTED—UNVERIFIED | `QUIT` retained in `Program.Main`; Quit and EOF scenarios from existing tests and manual runs | Same voluntary end-of-session behavior. |
| AGB-RULE-001 | IMPLEMENTED—UNVERIFIED | Room placements and Player TAKE/DROP/consumption; Potion identity and Weapon retention assertions (expected) | Consumed Potion leaves inventory; ordinary transfers remain. |
| AGB-RULE-002 | IMPLEMENTED—UNVERIFIED | Room placements and Player TAKE/DROP/consumption; Potion identity and Weapon retention assertions (expected) | Consumed Potion leaves inventory; ordinary transfers remain. |
| AGB-RULE-003 | IMPLEMENTED—UNVERIFIED | Player and Goblin state transitions; base fallback and overrides; Repeat-use and persistent removal cases (expected) | Different Items respond differently to USE. |
| AGB-RULE-004 | IMPLEMENTED—UNVERIFIED | Player and Goblin state transitions; base fallback and overrides; Repeat-use and persistent removal cases (expected) | Different Items respond differently to USE. |
| AGB-RULE-005 | IMPLEMENTED—UNVERIFIED | Player and Goblin state transitions; base fallback and overrides; Repeat-use and persistent removal cases (expected) | Different Items respond differently to USE. |
| AGB-NFR-001 | PARTIAL | Verb lookup, per-command syntax checks, preserved domain errors; Malformed/unknown syntax and lit-room error scenarios | Current six-command vocabulary only. |
| AGB-NFR-002 | PARTIAL | USE feedback; automated and manual scenarios; Expected normal, rejected, and interrupted outcomes | Demonstrations are specified; full course scenario includes Treasure and Victory. |
| AGB-NFR-003 | PARTIAL | USE feedback; automated and manual scenarios; Expected normal, rejected, and interrupted outcomes | Demonstrations are specified; full course scenario includes Treasure and Victory. |
| AGB-NFR-004 | PARTIAL | USE feedback; automated and manual scenarios; Expected normal, rejected, and interrupted outcomes | Demonstrations are specified; full course scenario includes Treasure and Victory. |
| AGB-NFR-005 | PARTIAL | Cumulative source and build instructions; `dotnet build` and `dotnet test` prescribed; not executed here | Final repository buildability remains a course-end deliverable. |
| AGB-NFR-006 | IMPLEMENTED—UNVERIFIED | Guarded room display; existing command-start Grue logic; Player-based dark-room display and Grue regression tests (expected) | Creature details remain concealed without illumination. |

## Verification log

| Lesson | Build | Automated tests | Manual scenarios |
|---|---|---|---|
| 01 | Student reported completion/push | See local Lesson 01 result | See local Lesson 01 result |
| 02 | Succeeded | 32 passed, 0 failed | Game launched; completion reported |
| 03 | Completion reported | See local result | See local result |
| 04 | Completion reported | See local result | See local result |
| 05 | Completion reported | See local result | See local result |
| 06 | Completion reported | See local result | See local result |
| 07 | Completion reported | See local result | See local result |
| 08 | Completion reported | See local result | See local result |
| 09 | Pending | Pending | Pending |
