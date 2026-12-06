# Requirement Traceability Matrix (RTM)

Lessons 01–02 — Dungeon, Player, Items and Inventory.
Lesson 01 completion/push was reported by the student. Lesson 02 verification is pending. Update IMPLEMENTED—UNVERIFIED rows to VERIFIED after checking build, tests and relevant manual scenarios. Keep PARTIAL rows partial until the full requirement is met.

| Requirement ID | Status | Evidence (Component, Artifact, Source File) | Notes |
|---|---|---|---|
| AGB-FR-001 | IMPLEMENTED—UNVERIFIED | Inherited `Room.Connect`; Room-connection regression tests | Three interconnected rooms remain available. |
| AGB-FR-002 | PARTIAL | Extended `ShowRoom`; LOOK in the three visible sample rooms | Dark-room visibility is not implemented. |
| AGB-FR-003 | PARTIAL | Inherited `TryMove`, GO; Movement regression tests and manual route | Ordinary exits work; closed-door blocking is not implemented. |
| AGB-FR-004 | PARTIAL | Inherited `TryMove`, GO; Invalid-direction and absent-exit tests | Ordinary invalid moves reject; doors and other blockers are not modeled. |
| AGB-FR-005 | NOT STARTED | — | Later lessons. |
| AGB-FR-006 | NOT STARTED | — | Later lessons. |
| AGB-FR-007 | NOT STARTED | — | Later lessons. |
| AGB-FR-008 | IMPLEMENTED—UNVERIFIED | `Room.Items`, `PlaceItem`, `ShowRoom`; Room-collection test; Gallery LOOK | Several collectible items in one room. |
| AGB-FR-009 | IMPLEMENTED—UNVERIFIED | `Player.TryTake`, TAKE branch; Transfer and rejection tests; manual TAKE | Current-room item selection. |
| AGB-FR-010 | IMPLEMENTED—UNVERIFIED | `Player.Inventory`, `ShowInventory`; Multi-item test; empty and populated INVENTORY | Multi-item possession and display. |
| AGB-FR-011 | IMPLEMENTED—UNVERIFIED | `Player.TryDrop`, `Room.PlaceItem`, DROP branch; Drop/retake test; manual route | Transfer to the current room. |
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
| AGB-RULE-001 | PARTIAL | Initial placement and transfer operations; Source/destination membership checks | Sample items occupy intended locations; cross-room setup duplicates are not prevented. |
| AGB-RULE-002 | IMPLEMENTED—UNVERIFIED | `TryTake`, `TryDrop`; Transfer and rejection tests | Successful operations move the original reference. |
| AGB-RULE-003 | PARTIAL | Persistent room and player collections; Travel/drop/retake tests; manual route | Item changes persist in this lesson's world state. |
| AGB-RULE-004 | NOT STARTED | — | Later lessons. |
| AGB-RULE-005 | NOT STARTED | — | Later lessons. |
| AGB-NFR-001 | IMPLEMENTED—UNVERIFIED | Console command loop; Manual command scenarios | Current features use a text interface. |
| AGB-NFR-002 | PARTIAL | `TryTake`, `TryDrop`, console messages; Success and rejection scenarios | Supported commands provide explanatory feedback. |
| AGB-NFR-003 | PARTIAL | Input and target checks, EOF handling; Inherited input tests; malformed-command scenarios | Supported invalid commands and targets are handled. |
| AGB-NFR-004 | NOT STARTED | — | Later lessons. |
| AGB-NFR-005 | NOT STARTED | — | Later lessons. |
| AGB-NFR-006 | NOT STARTED | — | Later lessons. |

## Verification log

| Lesson | Build | Automated tests | Manual scenarios |
|---|---|---|---|
| 01 | Student reported completion/push | See local Lesson 01 result | See local Lesson 01 result |
| 02 | Pending | Pending | Pending |
