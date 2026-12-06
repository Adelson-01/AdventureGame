# Requirement Traceability Matrix (RTM)

Lessons 01–10 — Completed implementation. Verification of the final checkpoint requires the actual build, automated tests, and manual scenarios. Lesson 02 build and 32/32 tests were observed; other prior lesson completion was reported by the student.

| Requirement ID | Status | Evidence (Component, Artifact, Source File) | Notes |
|---|---|---|---|
| AGB-FR-001 | IMPLEMENTED—UNVERIFIED | Room.Connect; Program.Main; RoomTests; RoomConnectionTests; LeverTests | Seven rooms; reciprocal graph and dynamic passage. |
| AGB-FR-002 | IMPLEMENTED—UNVERIFIED | Program.ShowRoom; GoCommand; LookCommand; LampTests; DoorTests; TreasureChestTests | Visible contents only. |
| AGB-FR-003 | IMPLEMENTED—UNVERIFIED | Player.TryMove; GoCommand; DoorTests; GoblinTests; LeverTests | Checks neighbor, door and guard before movement. |
| AGB-FR-004 | IMPLEMENTED—UNVERIFIED | Player.TryMove; GoCommand; PlayerTests; DoorTests; GoblinTests | Rejected movement retains location and gives feedback. |
| AGB-FR-005 | IMPLEMENTED—UNVERIFIED | Program.HasLight and ShowRoom; LampTests; GrueCommandTests | Carried and dropped active light; darkness hides content. |
| AGB-FR-006 | IMPLEMENTED—UNVERIFIED | Program.Main; Player.ReturnDirection; UseCommand.TryParseArguments; GrueCommandTests | Command-start hazard, grammar, actual retreat and lamp reactivation; extra alternate-exit and dropped-off-lamp tests. |
| AGB-FR-007 | IMPLEMENTED—UNVERIFIED | Lamp.Toggle/TryUse; UseCommand; LampTests; ItemUseTests | Switch state remains with item on transfer. |
| AGB-FR-008 | IMPLEMENTED—UNVERIFIED | Room.Items; Room.PlaceItem; ItemTests | Zero or more collectible objects. |
| AGB-FR-009 | IMPLEMENTED—UNVERIFIED | Player.TryTake; TakeCommand; TakeTests | Same reference moves from room to inventory. |
| AGB-FR-010 | IMPLEMENTED—UNVERIFIED | Player.Inventory; Program.ShowInventory; TakeTests | Multiple carried items and text listing. |
| AGB-FR-011 | IMPLEMENTED—UNVERIFIED | Player.TryDrop; DropCommand; TakeTests | Same reference moves to room and persists. |
| AGB-FR-012 | IMPLEMENTED—UNVERIFIED | UseCommand.Execute; Item.TryUse; ItemUseTests | Carried object selected before virtual dispatch. |
| AGB-FR-013 | IMPLEMENTED—UNVERIFIED | Lamp, Potion, Weapon, SpecializedItem; ItemUseTests; GrueCommandTests | Distinct effects and guards; recovery consumes potion. |
| AGB-FR-014 | IMPLEMENTED—UNVERIFIED | Door; TreasureChest; Program.Main; DoorTests; TreasureChestTests; GrueCommandTests | Iron Door and Chest locked; Wooden Door unlocked and initially closed. |
| AGB-FR-015 | IMPLEMENTED—UNVERIFIED | Door.TryOpen; TreasureChest.TryOpen; Player.Carries; DoorTests; TreasureChestTests | Exact compatible key; key retained. |
| AGB-FR-016 | IMPLEMENTED—UNVERIFIED | IOpenable; OpenCommand; Room.FindOpenable; DoorTests; TreasureChestTests | OPEN via interface; repeated open rejected. |
| AGB-FR-017 | IMPLEMENTED—UNVERIFIED | IInteractable; Lever; Room.PlaceInteractable; InteractCommand; LeverTests; InteractableTests | Dynamic reciprocal passage; repeated activation no change. |
| AGB-FR-018 | IMPLEMENTED—UNVERIFIED | Room.Goblins; PlaceGoblin; GoblinTests | Rooms support zero or more registered creatures. |
| AGB-FR-019 | IMPLEMENTED—UNVERIFIED | Goblin.TryBlockPassage; Program.Main Grue rule; GoblinTests; GrueCommandTests | Distinct triggers; Goblin guards one exit; Grue intercepts unsafe commands in darkness. |
| AGB-FR-020 | IMPLEMENTED—UNVERIFIED | Player.ReceiveGoblinAttack; Weapon.TryUse; Room.RemoveGoblin; GoblinTests; ItemUseTests | Wound, defeat, removal; passage available after weapon use. |
| AGB-FR-021 | IMPLEMENTED—UNVERIFIED | TreasureChest; Room.PlaceChest; TreasureChestTests | Locked chest contains designated Treasure. |
| AGB-FR-022 | IMPLEMENTED—UNVERIFIED | TreasureChest.TryOpen; TakeCommand; TreasureChestTests; GrueCommandTests | Single release, then TAKE transfers Treasure. |
| AGB-FR-023 | IMPLEMENTED—UNVERIFIED | Program.Main; Player.Carries; TreasureChestTests; GrueCommandTests | Victory checked by exact reference. |
| AGB-FR-024 | IMPLEMENTED—UNVERIFIED | Player.IsDefeated; Program.Main; GoblinTests; GrueCommandTests | Fatal Goblin and Grue paths terminate. |
| AGB-FR-025 | IMPLEMENTED—UNVERIFIED | Program.QUIT; NormalizeInput; InputTests; GrueCommandTests | Voluntary exit and EOF. |
| AGB-RULE-001 | IMPLEMENTED—UNVERIFIED | Program.Main; Room collections; TreasureChestTests; ItemUseTests | Unique setup, transfers and consumption. |
| AGB-RULE-002 | IMPLEMENTED—UNVERIFIED | Player.TryTake/TryDrop; TakeTests | Original references are transferred. |
| AGB-RULE-003 | IMPLEMENTED—UNVERIFIED | Door, Lever, Room, Player; GrueCommandTests | Persistence across commands and revisits. |
| AGB-RULE-004 | IMPLEMENTED—UNVERIFIED | ICommand, Item.TryUse, IOpenable, IInteractable; ItemUseTests | Unsupported commands and targets rejected. |
| AGB-RULE-005 | IMPLEMENTED—UNVERIFIED | ICommand, virtual TryUse, IOpenable, IInteractable; CommandDispatchTests | Distinct implementations and effects. |
| AGB-NFR-001 | IMPLEMENTED—UNVERIFIED | Program.Main; README.MD | Text console interface. |
| AGB-NFR-002 | IMPLEMENTED—UNVERIFIED | Command implementations, domain messages; GrueCommandTests | Normal feedback and intentional defeat. |
| AGB-NFR-003 | IMPLEMENTED—UNVERIFIED | NormalizeInput; ICommand.HasValidArguments; UseCommand parser; InputTests; GrueCommandTests | Unknown, malformed and unsupported input. |
| AGB-NFR-004 | IMPLEMENTED—UNVERIFIED | README.MD; GDD demonstration routes; GrueCommandTests | Run and record final demonstration scenarios. |
| AGB-NFR-005 | IMPLEMENTED—UNVERIFIED | AdventureGame.slnx; project files; README.MD | Clone, restore, build, test and run final repository. |
| AGB-NFR-006 | IMPLEMENTED—UNVERIFIED | ICommand.DescribeInterruptedAttempt; GrueCommandTests | Context-sensitive Grue feedback. |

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
| 09 | Completion reported | See local result | See local result |
| 10 | Pending | Pending | Pending |

After successful verification, mark only confirmed rows VERIFIED and record the build/test counts and demonstrated scenarios.
