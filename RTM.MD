# Requirement Traceability Matrix (RTM)

Lessons 01–05 — Dungeon, Inventory, Darkness, Commands and Lamp.
Lesson 01 completion/push was reported by the student. Lesson 02 build and 32/32 tests were observed; completion/push was reported by the student. Lesson 03 completion/push was reported by the student. Lesson 04 completion/push was reported. Lesson 05 verification is pending. Update IMPLEMENTED—UNVERIFIED rows to VERIFIED after checking build, tests and relevant manual scenarios. Keep PARTIAL rows partial until the full requirement is met.

| Requirement ID | Status | Evidence (Component, Artifact, Source File) | Notes |
|---|---|---|---|
| AGB-FR-001 | PARTIAL | Inherited Room/Player operations; GO and LOOK command classes; Movement and console regression scenarios | Existing dungeon slice retained; blocked doors are later requirements. |
| AGB-FR-002 | IMPLEMENTED—UNVERIFIED | `HasLight`, `ShowRoom(Player)`, GO/LOOK display calls; Captured *Archive* output with carried and dropped active *Lamp* (expected) | Both inventory and current‑room *Lamp*s contribute illumination. |
| AGB-FR-003 | PARTIAL | Inherited Room/Player operations; GO and LOOK command classes; Movement and console regression scenarios | Existing dungeon slice retained; blocked doors are later requirements. |
| AGB-FR-004 | PARTIAL | Inherited Room/Player operations; GO and LOOK command classes; Movement and console regression scenarios | Existing dungeon slice retained; blocked doors are later requirements. |
| AGB-FR-005 | IMPLEMENTED—UNVERIFIED | `HasLight`, `ShowRoom(Player)`, GO/LOOK display calls; Captured *Archive* output with carried and dropped active *Lamp* (expected) | Both inventory and current‑room *Lamp*s contribute illumination. |
| AGB-FR-006 | IMPLEMENTED—UNVERIFIED | Inline reactivation exception and centralized *Grue* branch; Reactivation with LOOK, unsafe USE, malformed USE, and SOUTH retreat after switch‑off (expected) | Light is checked before exceptional action tests. |
| AGB-FR-007 | IMPLEMENTED—UNVERIFIED | `Lamp.Toggle`, `Player.FindItem`, `UseCommand`; On/off, dropped‑*Lamp* illumination and recovery assertions (expected) | *Lamp* must be carried to toggle, not to emit light. |
| AGB-FR-008 | IMPLEMENTED—UNVERIFIED | Inherited transfer methods and one *Lamp* instance; Reference‑identity tests and TAKE/DROP scenarios (expected) | Transfers preserve *Lamp* identity and switch state. |
| AGB-FR-009 | IMPLEMENTED—UNVERIFIED | Inherited transfer methods and one *Lamp* instance; Reference‑identity tests and TAKE/DROP scenarios (expected) | Transfers preserve *Lamp* identity and switch state. |
| AGB-FR-010 | IMPLEMENTED—UNVERIFIED | Inherited transfer methods and one *Lamp* instance; Reference‑identity tests and TAKE/DROP scenarios (expected) | Transfers preserve *Lamp* identity and switch state. |
| AGB-FR-011 | IMPLEMENTED—UNVERIFIED | Inherited transfer methods and one *Lamp* instance; Reference‑identity tests and TAKE/DROP scenarios (expected) | Transfers preserve *Lamp* identity and switch state. |
| AGB-FR-012 | PARTIAL | USE grammar and *Lamp*‑specific operation; Normal unsupported‑USE, uncarried‑target, and absent‑target checks (expected) | Potion and Weapon use effects remain outside this lesson. |
| AGB-FR-013 | PARTIAL | USE grammar and *Lamp*‑specific operation; Normal unsupported‑USE, uncarried‑target, and absent‑target checks (expected) | Potion and Weapon use effects remain outside this lesson. |
| AGB-FR-014 | NOT STARTED | — | Later lessons. |
| AGB-FR-015 | NOT STARTED | — | Later lessons. |
| AGB-FR-016 | NOT STARTED | — | Later lessons. |
| AGB-FR-017 | NOT STARTED | — | Later lessons. |
| AGB-FR-018 | NOT STARTED | — | Later lessons. |
| AGB-FR-019 | NOT STARTED | — | Later lessons. |
| AGB-FR-020 | NOT STARTED | — | Later lessons. |
| AGB-FR-021 | NOT STARTED | — | Later lessons. |
| AGB-FR-022 | NOT STARTED | — | Later lessons. |
| AGB-FR-023 | NOT STARTED | — | Later lessons. |
| AGB-FR-024 | PARTIAL | Existing Grue termination in `Program.Main`; Fatal GO/TAKE console tests | Grue defeat only; other defeat conditions remain outside this slice. |
| AGB-FR-025 | IMPLEMENTED—UNVERIFIED | `QUIT` retained in `Program.Main`; Quit and EOF scenarios from existing tests and manual runs | Same voluntary end-of-session behavior. |
| AGB-RULE-001 | IMPLEMENTED—UNVERIFIED | Inherited transfer methods and one *Lamp* instance; Reference‑identity tests and TAKE/DROP scenarios (expected) | Transfers preserve *Lamp* identity and switch state. |
| AGB-RULE-002 | IMPLEMENTED—UNVERIFIED | Inherited transfer methods and one *Lamp* instance; Reference‑identity tests and TAKE/DROP scenarios (expected) | Transfers preserve *Lamp* identity and switch state. |
| AGB-RULE-003 | IMPLEMENTED—UNVERIFIED | Inherited transfer methods and one *Lamp* instance; Reference‑identity tests and TAKE/DROP scenarios (expected) | Transfers preserve *Lamp* identity and switch state. |
| AGB-RULE-004 | PARTIAL | USE grammar and *Lamp*‑specific operation; Normal unsupported‑USE, uncarried‑target, and absent‑target checks (expected) | Potion and Weapon use effects remain outside this lesson. |
| AGB-RULE-005 | PARTIAL | USE grammar and *Lamp*‑specific operation; Normal unsupported‑USE, uncarried‑target, and absent‑target checks (expected) | Potion and Weapon use effects remain outside this lesson. |
| AGB-NFR-001 | PARTIAL | Verb lookup, per-command syntax checks, preserved domain errors; Malformed/unknown syntax and lit-room error scenarios | Current six-command vocabulary only. |
| AGB-NFR-002 | PARTIAL | USE feedback and `DescribeInterruptedAttempt`; Input, narrative, and precedence tests (expected) | The game still implements a subset of final commands and outcomes. |
| AGB-NFR-003 | PARTIAL | USE feedback and `DescribeInterruptedAttempt`; Input, narrative, and precedence tests (expected) | The game still implements a subset of final commands and outcomes. |
| AGB-NFR-004 | NOT STARTED | — | Later lessons. |
| AGB-NFR-005 | PARTIAL | Existing application and test solution; `dotnet build`, `dotnet test`, `dotnet run` steps (expected) | Final repository delivery is a course‑end requirement. |
| AGB-NFR-006 | PARTIAL | USE feedback and `DescribeInterruptedAttempt`; Input, narrative, and precedence tests (expected) | The game still implements a subset of final commands and outcomes. |

## Verification log

| Lesson | Build | Automated tests | Manual scenarios |
|---|---|---|---|
| 01 | Student reported completion/push | See local Lesson 01 result | See local Lesson 01 result |
| 02 | Succeeded | 32 passed, 0 failed | Game launched; completion reported |
| 03 | Completion reported | See local result | See local result |
| 04 | Completion reported | See local result | See local result |
| 05 | Pending | Pending | Pending |
