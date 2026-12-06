# Requirement Traceability Matrix (RTM)

Lessons 01–07 — Dungeon, Inventory, Darkness, Commands, Lamp, Doors and Levers.
Lesson 01 completion/push was reported by the student. Lesson 02 build and 32/32 tests were observed; completion/push was reported by the student. Lesson 03 completion/push was reported by the student. Lesson 04 completion/push was reported. Lesson 05 completion/push was reported. Lesson 06 completion/push was reported. Lesson 07 verification is pending. Update IMPLEMENTED—UNVERIFIED rows to VERIFIED after checking build, tests and relevant manual scenarios. Keep PARTIAL rows partial until the full requirement is met.

| Requirement ID | Status | Evidence (Component, Artifact, Source File) | Notes |
|---|---|---|---|
| AGB-FR-001 | IMPLEMENTED—UNVERIFIED | Workshop, validated reciprocal `Room.Connect`, inherited `TryMove`; Initial-null, reciprocal-identity, before/after GO, and post-interaction Door travel checks (expected) | Connection creation is delegated to Room; existing movement and Door checks remain. |
| AGB-FR-002 | IMPLEMENTED—UNVERIFIED | Guarded `ShowRoom(Player)` with Lever status; Visible Storage and inherited dark Archive checks (expected) | Every local Lever appears only through visible-room formatting. |
| AGB-FR-003 | IMPLEMENTED—UNVERIFIED | Workshop, validated reciprocal `Room.Connect`, inherited `TryMove`; Initial-null, reciprocal-identity, before/after GO, and post-interaction Door travel checks (expected) | Connection creation is delegated to Room; existing movement and Door checks remain. |
| AGB-FR-004 | IMPLEMENTED—UNVERIFIED | Workshop, validated reciprocal `Room.Connect`, inherited `TryMove`; Initial-null, reciprocal-identity, before/after GO, and post-interaction Door travel checks (expected) | Connection creation is delegated to Room; existing movement and Door checks remain. |
| AGB-FR-005 | IMPLEMENTED—UNVERIFIED | Guarded `ShowRoom(Player)` with Lever status; Visible Storage and inherited dark Archive checks (expected) | Every local Lever appears only through visible-room formatting. |
| AGB-FR-006 | IMPLEMENTED—UNVERIFIED | Inherited central hazard and new interrupted INTERACT narration; Dark-Archive and malformed-command console tests (expected) | INTERACT is unsafe in unlit darkness unless general established exceptions apply. |
| AGB-FR-007 | IMPLEMENTED—UNVERIFIED | Existing `HasLight`, Lamp, command-start hazard; Archive visibility and OPEN-in-darkness scenarios (expected) | Inherited illumination and Grue behavior are preserved. |
| AGB-FR-008 | IMPLEMENTED—UNVERIFIED | Inherited transfer methods and one *Lamp* instance; Reference‑identity tests and TAKE/DROP scenarios (expected) | Transfers preserve *Lamp* identity and switch state. |
| AGB-FR-009 | IMPLEMENTED—UNVERIFIED | Inherited transfer methods and one *Lamp* instance; Reference‑identity tests and TAKE/DROP scenarios (expected) | Transfers preserve *Lamp* identity and switch state. |
| AGB-FR-010 | IMPLEMENTED—UNVERIFIED | Inherited transfer methods and one *Lamp* instance; Reference‑identity tests and TAKE/DROP scenarios (expected) | Transfers preserve *Lamp* identity and switch state. |
| AGB-FR-011 | IMPLEMENTED—UNVERIFIED | Inherited transfer methods and one *Lamp* instance; Reference‑identity tests and TAKE/DROP scenarios (expected) | Transfers preserve *Lamp* identity and switch state. |
| AGB-FR-012 | PARTIAL | USE grammar and *Lamp*‑specific operation; Normal unsupported‑USE, uncarried‑target, and absent‑target checks (expected) | Potion and Weapon use effects remain outside this lesson. |
| AGB-FR-013 | PARTIAL | USE grammar and *Lamp*‑specific operation; Normal unsupported‑USE, uncarried‑target, and absent‑target checks (expected) | Potion and Weapon use effects remain outside this lesson. |
| AGB-FR-014 | PARTIAL | `Door.IsLocked`, `Door.IsOpen`, guarded `TryOpen`; Locked-door direct tests and manual attempt (expected) | Locked Door implemented; the required treasure chest is not yet present. |
| AGB-FR-015 | PARTIAL | Compatible Item reference, `Door.TryOpen`, `OpenCommand`; Exact-key and non-consumption test; play path (expected) | Door slice supports inventory checking and unlocking; the final chest is not yet implemented. |
| AGB-FR-016 | PARTIAL | Unlocked and repeated Door opening; Unlocked-door and repeated-OPEN assertions (expected) | Door slice implemented; other openable objects are not yet built. |
| AGB-FR-017 | IMPLEMENTED—UNVERIFIED | Lever, `Room.PlaceLever`, `InteractCommand`; Direct state tests and console activation/repetition scenarios (expected) | The Lever slice enables a previously unavailable passage; other interactive objects remain outside this lesson. |
| AGB-FR-018 | NOT STARTED | — | Later lessons. |
| AGB-FR-019 | NOT STARTED | — | Later lessons. |
| AGB-FR-020 | NOT STARTED | — | Later lessons. |
| AGB-FR-021 | NOT STARTED | — | Later lessons. |
| AGB-FR-022 | NOT STARTED | — | Later lessons. |
| AGB-FR-023 | NOT STARTED | — | Later lessons. |
| AGB-FR-024 | PARTIAL | Existing Grue termination in `Program.Main`; Fatal GO/TAKE console tests | Grue defeat only; other defeat conditions remain outside this slice. |
| AGB-FR-025 | IMPLEMENTED—UNVERIFIED | `QUIT` retained in `Program.Main`; Quit and EOF scenarios from existing tests and manual runs | Same voluntary end-of-session behavior. |
| AGB-RULE-001 | IMPLEMENTED—UNVERIFIED | Lever placement guard, derived `IsActivated`, persistent Room links; Local name lookup, remote command rejection, multiple placement, duplicate-name rejection, activation, and repeated-interaction checks (expected) | Workshop is not recreated; connected Room identities persist. |
| AGB-RULE-002 | IMPLEMENTED—UNVERIFIED | Existing item transfers, shared Door instance, guarded state; Identity and state-persistence tests (expected) | Key remains carried, and Door state persists without duplicated objects. |
| AGB-RULE-003 | IMPLEMENTED—UNVERIFIED | Lever placement guard, derived `IsActivated`, persistent Room links; Local name lookup, remote command rejection, multiple placement, duplicate-name rejection, activation, and repeated-interaction checks (expected) | Workshop is not recreated; connected Room identities persist. |
| AGB-RULE-004 | PARTIAL | INTERACT syntax and unsupported-target feedback; Grammar and normal-failure checks (expected) | Additional capabilities of the completed game remain unfinished. |
| AGB-RULE-005 | PARTIAL | USE grammar and *Lamp*‑specific operation; Normal unsupported‑USE, uncarried‑target, and absent‑target checks (expected) | Potion and Weapon use effects remain outside this lesson. |
| AGB-NFR-001 | PARTIAL | Verb lookup, per-command syntax checks, preserved domain errors; Malformed/unknown syntax and lit-room error scenarios | Current six-command vocabulary only. |
| AGB-NFR-002 | PARTIAL | INTERACT syntax and unsupported-target feedback; Grammar and normal-failure checks (expected) | Additional capabilities of the completed game remain unfinished. |
| AGB-NFR-003 | PARTIAL | INTERACT syntax and unsupported-target feedback; Grammar and normal-failure checks (expected) | Additional capabilities of the completed game remain unfinished. |
| AGB-NFR-004 | NOT STARTED | — | Later lessons. |
| AGB-NFR-005 | PARTIAL | Existing source project, tests, and run instructions; `dotnet build`, `dotnet test`, `dotnet run` (expected) | Final-repository delivery is a course-end requirement. |
| AGB-NFR-006 | IMPLEMENTED—UNVERIFIED | Inherited central hazard and new interrupted INTERACT narration; Dark-Archive and malformed-command console tests (expected) | INTERACT is unsafe in unlit darkness unless general established exceptions apply. |

## Verification log

| Lesson | Build | Automated tests | Manual scenarios |
|---|---|---|---|
| 01 | Student reported completion/push | See local Lesson 01 result | See local Lesson 01 result |
| 02 | Succeeded | 32 passed, 0 failed | Game launched; completion reported |
| 03 | Completion reported | See local result | See local result |
| 04 | Completion reported | See local result | See local result |
| 05 | Completion reported | See local result | See local result |
| 06 | Completion reported | See local result | See local result |
| 07 | Pending | Pending | Pending |
