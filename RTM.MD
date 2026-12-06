# Requirement Traceability Matrix (RTM)

Lessons 01–04 — Dungeon, Inventory, Darkness and Command Refactoring.
Lesson 01 completion/push was reported by the student. Lesson 02 build and 32/32 tests were observed; completion/push was reported by the student. Lesson 03 completion/push was reported by the student. Lesson 04 verification is pending. Update IMPLEMENTED—UNVERIFIED rows to VERIFIED after checking build, tests and relevant manual scenarios. Keep PARTIAL rows partial until the full requirement is met.

| Requirement ID | Status | Evidence (Component, Artifact, Source File) | Notes |
|---|---|---|---|
| AGB-FR-001 | PARTIAL | Inherited Room/Player operations; GO and LOOK command classes; Movement and console regression scenarios | Existing dungeon slice retained; blocked doors are later requirements. |
| AGB-FR-002 | PARTIAL | Inherited Room/Player operations; GO and LOOK command classes; Movement and console regression scenarios | Existing dungeon slice retained; blocked doors are later requirements. |
| AGB-FR-003 | PARTIAL | Inherited Room/Player operations; GO and LOOK command classes; Movement and console regression scenarios | Existing dungeon slice retained; blocked doors are later requirements. |
| AGB-FR-004 | PARTIAL | Inherited Room/Player operations; GO and LOOK command classes; Movement and console regression scenarios | Existing dungeon slice retained; blocked doors are later requirements. |
| AGB-FR-005 | PARTIAL | Inherited lighting and return direction; centralized Grue branch; Existing Grue tests; fatal/retreat manual scenarios | Lamp illumination and reactivation remain deferred. |
| AGB-FR-006 | PARTIAL | Inherited lighting and return direction; centralized Grue branch; Existing Grue tests; fatal/retreat manual scenarios | Lamp illumination and reactivation remain deferred. |
| AGB-FR-007 | NOT STARTED | — | Later lessons. |
| AGB-FR-008 | IMPLEMENTED—UNVERIFIED | Player inventory and transfers delegated by TAKE/DROP; `CommandDispatchTests`, inherited item identity tests | No new physical-item representation or transfer rule. |
| AGB-FR-009 | IMPLEMENTED—UNVERIFIED | Player inventory and transfers delegated by TAKE/DROP; `CommandDispatchTests`, inherited item identity tests | No new physical-item representation or transfer rule. |
| AGB-FR-010 | IMPLEMENTED—UNVERIFIED | Player inventory and transfers delegated by TAKE/DROP; `CommandDispatchTests`, inherited item identity tests | No new physical-item representation or transfer rule. |
| AGB-FR-011 | IMPLEMENTED—UNVERIFIED | Player inventory and transfers delegated by TAKE/DROP; `CommandDispatchTests`, inherited item identity tests | No new physical-item representation or transfer rule. |
| AGB-FR-012 | NOT STARTED | — | Later lessons. |
| AGB-FR-013 | NOT STARTED | — | Later lessons. |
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
| AGB-RULE-001 | IMPLEMENTED—UNVERIFIED | Player inventory and transfers delegated by TAKE/DROP; `CommandDispatchTests`, inherited item identity tests | No new physical-item representation or transfer rule. |
| AGB-RULE-002 | IMPLEMENTED—UNVERIFIED | Player inventory and transfers delegated by TAKE/DROP; `CommandDispatchTests`, inherited item identity tests | No new physical-item representation or transfer rule. |
| AGB-RULE-003 | IMPLEMENTED—UNVERIFIED | Player inventory and transfers delegated by TAKE/DROP; `CommandDispatchTests`, inherited item identity tests | No new physical-item representation or transfer rule. |
| AGB-RULE-004 | NOT STARTED | — | Later lessons. |
| AGB-RULE-005 | NOT STARTED | — | Later lessons. |
| AGB-NFR-001 | PARTIAL | Verb lookup, per-command syntax checks, preserved domain errors; Malformed/unknown syntax and lit-room error scenarios | Current six-command vocabulary only. |
| AGB-NFR-002 | PARTIAL | Verb lookup, per-command syntax checks, preserved domain errors; Malformed/unknown syntax and lit-room error scenarios | Current six-command vocabulary only. |
| AGB-NFR-003 | PARTIAL | Verb lookup, per-command syntax checks, preserved domain errors; Malformed/unknown syntax and lit-room error scenarios | Current six-command vocabulary only. |
| AGB-NFR-004 | NOT STARTED | — | Later lessons. |
| AGB-NFR-005 | IMPLEMENTED—UNVERIFIED | Existing C# application and xUnit solution; `dotnet build` and `dotnet test` steps | Run the commands to record actual results. |
| AGB-NFR-006 | IMPLEMENTED—UNVERIFIED | `ICommand.DescribeInterruptedAttempt` implementations; Added narrative assertions and manual Grue scenarios | Narration is command-sensitive; exact wording remains illustrative. |

## Verification log

| Lesson | Build | Automated tests | Manual scenarios |
|---|---|---|---|
| 01 | Student reported completion/push | See local Lesson 01 result | See local Lesson 01 result |
| 02 | Succeeded | 32 passed, 0 failed | Game launched; completion reported |
| 03 | Completion reported | See local result | See local result |
| 04 | Pending | Pending | Pending |
