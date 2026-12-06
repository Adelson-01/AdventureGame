# Requirement Traceability Matrix (RTM)

Lesson 01 — Dungeon and Player.
Statuses reflect implementation only; no test execution has been recorded. Update AGB-FR-001 to VERIFIED after build, tests and manual checks succeed. Keep PARTIAL rows partial until the full requirement is met.

| Requirement ID | Status | Evidence (Component, Artifact, Source File) | Notes |
|---|---|---|---|
| AGB-FR-001 | IMPLEMENTED—UNVERIFIED | Room.Connect; RoomTests; RoomConnectionTests | Three-room dungeon; build/test pending. |
| AGB-FR-002 | PARTIAL | Program.ShowRoom; PlayerTests; manual LOOK | Visible-room slice; darkness later. |
| AGB-FR-003 | PARTIAL | Player.TryMove; PlayerTests; manual GO | Door blocking later. |
| AGB-FR-004 | PARTIAL | Player.TryMove; PlayerTests; GO NORTH and GO UP | Missing and invalid exits; doors later. |
| AGB-FR-005 | NOT STARTED | — | Later lessons. |
| AGB-FR-006 | NOT STARTED | — | Later lessons. |
| AGB-FR-007 | NOT STARTED | — | Later lessons. |
| AGB-FR-008 | NOT STARTED | — | Later lessons. |
| AGB-FR-009 | NOT STARTED | — | Later lessons. |
| AGB-FR-010 | NOT STARTED | — | Later lessons. |
| AGB-FR-011 | NOT STARTED | — | Later lessons. |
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
| AGB-FR-024 | NOT STARTED | — | Later lessons. |
| AGB-FR-025 | NOT STARTED | — | Later lessons. |
| AGB-RULE-001 | NOT STARTED | — | Later lessons. |
| AGB-RULE-002 | NOT STARTED | — | Later lessons. |
| AGB-RULE-003 | PARTIAL | Player.CurrentRoom; RoomTests; PlayerTests | Location/links persist. |
| AGB-RULE-004 | NOT STARTED | — | Later lessons. |
| AGB-RULE-005 | NOT STARTED | — | Later lessons. |
| AGB-NFR-001 | PARTIAL | Program.Main; manual commands | Introductory text interface. |
| AGB-NFR-002 | PARTIAL | Program.Main; Player.TryMove; manual grammar feedback | Introductory command feedback. |
| AGB-NFR-003 | PARTIAL | Program.NormalizeInput; InputTests; manual EOF | Introductory input validation. |
| AGB-NFR-004 | NOT STARTED | — | Later lessons. |
| AGB-NFR-005 | NOT STARTED | — | Later lessons. |
| AGB-NFR-006 | NOT STARTED | — | Later lessons. |

## Verification log

| Lesson | Build | Automated tests | Manual scenarios |
|---|---|---|---|
| 01 | Pending | Pending | Pending |
