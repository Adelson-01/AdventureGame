# Adventure Game

COMP2400 — Project 01. A C# console adventure developed incrementally through lessons 01–10.

## Prerequisites

- .NET SDK matching the target framework in the project files.
- Git.
- VS Code or another C# editor (optional).

## Clone, build, test and run

Clone the public URL shown on the repository's GitHub Code menu, then open a terminal in the cloned AdventureGame folder:

```sh
git clone <public-repository-url>
cd AdventureGame
dotnet restore
dotnet build
dotnet test
dotnet run --project src/AdventureGame
```

Replace the placeholder with the repository's real URL, without angle brackets.

## Lesson 01 — Dungeon and Player

- Three linked rooms: Entrance, Gallery and Archive.
- The player can inspect a room, move through a valid exit, and quit.
- Invalid directions and malformed commands leave the current location unchanged.

| Command | Purpose |
|---|---|
| GO EAST / WEST / NORTH / SOUTH | Move in a cardinal direction. |
| LOOK | Inspect the current room. |
| QUIT | Finish the session. |

Example route from Entrance: GO EAST, GO NORTH, GO SOUTH, GO WEST, QUIT.

Automated tests reside in tests/AdventureGame.Tests. The cumulative requirement matrix is RTM.MD.

## Repository structure

- src/AdventureGame: console game source.
- tests/AdventureGame.Tests: xUnit tests.
- RTM.MD: requirement coverage and verification log.

## Lesson 02 — Items, Take, Drop, and Inventory

Gallery contains Old Coin and Copper Ring; Archive contains Brass Token.

| Command | Purpose |
|---|---|
| TAKE <item name> | Pick up an item from the current room. |
| DROP <item name> | Leave a carried item in the current room. |
| INVENTORY | List carried items and their descriptions. |

Items retain their identity when transferred and persist in their current location during the session. Item names are case-insensitive and may contain multiple words.

## Lesson 03 — Darkness and Grue

Archive is normally dark. On entry its description, exits and items are hidden. Only QUIT and an actual retreat (GO SOUTH from Archive) are safe well-formed commands in darkness. Malformed commands do not trigger the hazard. Other well-formed attempts cause a Grue defeat before their normal effects.

## Progress

- Lesson 01: Dungeon and Player.
- Lesson 02: Items and Inventory; build and 32 tests passed.
- Lesson 03: Darkness and Grue; verify build, tests and manual gameplay before committing.
