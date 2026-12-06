# Requirement Traceability Matrix (RTM)

Lessons 01–06 — Dungeon, Inventory, Darkness, Commands, Lamp and Doors.
Lesson 01 completion/push was reported by the student. Lesson 02 build and 32/32 tests were observed; completion/push was reported by the student. Lesson 03 completion/push was reported by the student. Lesson 04 completion/push was reported. Lesson 05 completion/push was reported. Lesson 06 verification is pending. Update IMPLEMENTED—UNVERIFIED rows to VERIFIED after checking build, tests and relevant manual scenarios. Keep PARTIAL rows partial until the full requirement is met.

| Requirement ID | Status | Evidence (Component, Artifact, Source File) | Notes |
|---|---|---|---|
| AGB-FR-001 | IMPLEMENTED—UNVERIFIED | Storage connection, Door association, `Player.TryMove`; Door-state and blocked/allowed movement tests; play path (expected) | The Room graph remains reciprocal; movement is blocked while Door is closed. |
| AGB-FR-002 | IMPLEMENTED—UNVERIFIED | Storage connection, Door association, `Player.TryMove`; Door-state and blocked/allowed movement tests; play path (expected) | The Room graph remains reciprocal; movement is blocked while Door is closed. |
| AGB-FR-003 | IMPLEMENTED—UNVERIFIED | Storage connection, Door association, `Player.TryMove`; Door-state and blocked/allowed movement tests; play path (expected) | The Room graph remains reciprocal; movement is blocked while Door is closed. |
| AGB-FR-004 | IMPLEMENTED—UNVERIFIED | Storage connection, Door association, `Player.TryMove`; Door-state and blocked/allowed movement tests; play path (expected) | The Room graph remains reciprocal; movement is blocked while Door is closed. |
| AGB-FR-005 | IMPLEMENTED—UNVERIFIED | Existing `HasLight`, Lamp, command-start hazard; Archive visibility and OPEN-in-darkness scenarios (expected) | Inherited illumination and Grue behavior are preserved. |
| AGB-FR-006 | IMPLEMENTED—UNVERIFIED | Existing `HasLight`, Lamp, command-start hazard; Archive visibility and OPEN-in-darkness scenarios (expected) | Inherited illumination and Grue behavior are preserved. |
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
| AGB-FR-017 | NOT STARTED | — | Later lessons. |
| AGB-FR-018 | NOT STARTED | — | Later lessons. |
| AGB-FR-019 | NOT STARTED | — | Later lessons. |
| AGB-FR-020 | NOT STARTED | — | Later lessons. |
| AGB-FR-021 | NOT STARTED | — | Later lessons. |
| AGB-FR-022 | NOT STARTED | — | Later lessons. |
| AGB-FR-023 | NOT STARTED | — | Later lessons. |
| AGB-FR-024 | PARTIAL | Existing Grue termination in `Program.Main`; Fatal GO/TAKE console tests | Grue defeat only; other defeat conditions remain outside this slice. |
| AGB-FR-025 | IMPLEMENTED—UNVERIFIED | `QUIT` retained in `Program.Main`; Quit and EOF scenarios from existing tests and manual runs | Same voluntary end-of-session behavior. |
| AGB-RULE-001 | IMPLEMENTED—UNVERIFIED | Existing item transfers, shared Door instance, guarded state; Identity and state-persistence tests (expected) | Key remains carried, and Door state persists without duplicated objects. |
| AGB-RULE-002 | IMPLEMENTED—UNVERIFIED | Existing item transfers, shared Door instance, guarded state; Identity and state-persistence tests (expected) | Key remains carried, and Door state persists without duplicated objects. |
| AGB-RULE-003 | IMPLEMENTED—UNVERIFIED | Existing item transfers, shared Door instance, guarded state; Identity and state-persistence tests (expected) | Key remains carried, and Door state persists without duplicated objects. |
| AGB-RULE-004 | PARTIAL | `OpenCommand` ordinary target lookup and Door failures; Missing-target and wrong-Key scenarios (expected) | OPEN handles unsupported targets; additional final-game capabilities remain. |
| AGB-RULE-005 | PARTIAL | USE grammar and *Lamp*‑specific operation; Normal unsupported‑USE, uncarried‑target, and absent‑target checks (expected) | Potion and Weapon use effects remain outside this lesson. |
| AGB-NFR-001 | PARTIAL | Verb lookup, per-command syntax checks, preserved domain errors; Malformed/unknown syntax and lit-room error scenarios | Current six-command vocabulary only. |
| AGB-NFR-002 | PARTIAL | OPEN feedback, grammar and interrupted-attempt narration; Console-input and Grue precedence tests (expected) | Other final-game commands remain deferred. |
| AGB-NFR-003 | PARTIAL | OPEN feedback, grammar and interrupted-attempt narration; Console-input and Grue precedence tests (expected) | Other final-game commands remain deferred. |
| AGB-NFR-004 | NOT STARTED | — | Later lessons. |
| AGB-NFR-005 | PARTIAL | Existing source and test projects; `dotnet build`, `dotnet test`, `dotnet run` steps (expected) | Final repository delivery is a course-end requirement. |
| AGB-NFR-006 | PARTIAL | OPEN feedback, grammar and interrupted-attempt narration; Console-input and Grue precedence tests (expected) | Other final-game commands remain deferred. |

## Verification log

| Lesson | Build | Automated tests | Manual scenarios |
|---|---|---|---|
| 01 | Student reported completion/push | See local Lesson 01 result | See local Lesson 01 result |
| 02 | Succeeded | 32 passed, 0 failed | Game launched; completion reported |
| 03 | Completion reported | See local result | See local result |
| 04 | Completion reported | See local result | See local result |
| 05 | Completion reported | See local result | See local result |
| 06 | Pending | Pending | Pending |
