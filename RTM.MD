

\# Requirements Traceability Matrix (RTM)



\## Project



\*\*Project:\*\* Adventure Game

\*\*Language:\*\* C#

\*\*Framework:\*\* .NET 10

\*\*Test Framework:\*\* xUnit

\*\*Requirements Source:\*\* Adventure Game — Game Bible, revision 2026.10.14



\## Verification Legend



\- \*\*Automated:\*\* Covered by the named automated test class.

\- \*\*Manual:\*\* Requires verification through the running console application.

\- \*\*Implemented:\*\* The requirement has an implementation in the application.

\- \*\*Bonus:\*\* Additional functionality beyond the baseline Game Bible requirements.



Automated test class references identify the relevant test area. They do not imply that every possible edge case has been tested.



\## Functional Requirements



| ID | Requirement | Implementation Evidence | Verification Evidence | Status |

|---|---|---|---|---|

| AGB-FR-001 | The dungeon contains multiple interconnected rooms. | `Room.cs`, `Program.cs` | `RoomConnectionTests.cs`, `RoomTests.cs` | Implemented / Automated |

| AGB-FR-002 | Each room provides a description and displays visible contents. | `Room.cs`, `Program.ShowRoom()` | `RoomTests.cs`; manual room inspection | Implemented / Automated + Manual |

| AGB-FR-003 | The player moves between rooms using GO; closed doors block movement. | `GoCommand.cs`, `Player.cs`, `Room.cs`, `Door.cs` | `RoomConnectionTests.cs`, `DoorTests.cs` | Implemented / Automated |

| AGB-FR-004 | Invalid movement is rejected without moving the player. | `GoCommand.cs`, `Player.cs` | `InputTest.cs`, `RoomConnectionTests.cs` | Implemented / Automated |

| AGB-FR-005 | Darkness prevents the player from seeing room descriptions and contents. | `Program.HasLight()`, `Program.ShowRoom()`, `Room.cs` | `DarknessStateTests.cs`, `GrueCommandTests.cs` | Implemented / Automated |

| AGB-FR-006 | The Grue defeats the player when an unsafe accepted gameplay command is attempted in darkness. Safe retreat and lamp reactivation remain possible. | `Program.Main()`, `Program.HasLight()`, `Player.cs` | `GrueCommandTests.cs`, `DarknessStateTests.cs` | Implemented / Automated |

| AGB-FR-007 | A carried lamp can be toggled and illuminates a dark room while active. | `Lamp.cs`, `UseCommand.cs`, `Program.HasLight()` | `ItemUseTests.cs`, `GrueCommandTests.cs` | Implemented / Automated |

| AGB-FR-008 | Rooms can contain items. | `Room.cs`, `Item.cs` | `ItemTests.cs`, `RoomTests.cs` | Implemented / Automated |

| AGB-FR-009 | The player can take available items from a room. | `TakeCommand.cs`, `Player.cs`, `Room.cs` | `TakeTests.cs`, `ItemTests.cs` | Implemented / Automated |

| AGB-FR-010 | The player can carry multiple items and inspect the inventory. | `Player.cs`, `InventoryCommand.cs`, `Program.ShowInventory()` | `PlayerTest.cs`, `ItemTests.cs` | Implemented / Automated |

| AGB-FR-011 | The player can drop carried items into the current room. | `DropCommand.cs`, `Player.cs`, `Room.cs` | `PlayerTest.cs`, `ItemTests.cs` | Implemented / Automated |

| AGB-FR-012 | The player can use carried items. | `UseCommand.cs`, `Item.cs` and specialized item classes | `ItemUseTests.cs` | Implemented / Automated |

| AGB-FR-013 | Lamp, potion, and weapon have their required specialized behaviors. | `Lamp.cs`, `Potion.cs`, `Weapon.cs`, `UseCommand.cs` | `ItemUseTests.cs`, `GoblinTests.cs` | Implemented / Automated |

| AGB-FR-014 | Doors and containers can be locked; closed doors prevent passage. | `Door.cs`, `TreasureChest.cs`, `IOpenable.cs`, `GoCommand.cs` | `DoorTests.cs`, `TreasureChestTests.cs` | Implemented / Automated |

| AGB-FR-015 | Opening a locked object requires its compatible key; keys are not consumed. | `OpenCommand.cs`, `Door.cs`, `TreasureChest.cs` | `DoorTests.cs`, `TreasureChestTests.cs` | Implemented / Automated |

| AGB-FR-016 | Openable objects maintain their open state and handle repeated opening attempts. | `IOpenable.cs`, `Door.cs`, `TreasureChest.cs`, `OpenCommand.cs` | `DoorTests.cs`, `TreasureChestTests.cs` | Implemented / Automated |

| AGB-FR-017 | Interacting with a lever enables its associated passage and repeated interaction does not undo it. | `Lever.cs`, `IInteractable.cs`, `InteractCommand.cs` | `LeverTests.cs`, `InteractableTests.cs` | Implemented / Automated |

| AGB-FR-018 | Rooms can contain creatures. | `Room.cs`, `Goblin.cs` | `GoblinTests.cs`, `RoomTests.cs` | Implemented / Automated |

| AGB-FR-019 | Creatures can affect player movement and encounters according to their behavior. | `Goblin.cs`, `Player.cs`, `GoCommand.cs` | `GoblinTests.cs` | Implemented / Automated |

| AGB-FR-020 | A Goblin guards a designated exit; a healthy player is wounded and blocked, while a wounded player is defeated. A defeated Goblin no longer blocks the exit. | `Goblin.cs`, `Player.cs`, `GoCommand.cs`, `Weapon.cs` | `GoblinTests.cs` | Implemented / Automated |

| AGB-FR-021 | The treasure chest begins locked and contains the treasure. | `TreasureChest.cs`, `Room.cs`, `Program.Main()` | `TreasureChestTests.cs` | Implemented / Automated |

| AGB-FR-022 | The treasure is inaccessible until the chest has been unlocked and opened. | `TreasureChest.cs`, `OpenCommand.cs`, `TakeCommand.cs` | `TreasureChestTests.cs`, `TakeTests.cs` | Implemented / Automated |

| AGB-FR-023 | Obtaining the treasure completes the game with a victory message. | `Program.Main()`, `Player.cs` | Manual successful treasure-recovery playthrough | Implemented / Manual |

| AGB-FR-024 | The game ends when the player is defeated. | `Program.Main()`, `Player.cs` | `GrueCommandTests.cs`, `GoblinTests.cs` | Implemented / Automated |

| AGB-FR-025 | The player can exit the game using QUIT. | `Program.Main()` | Manual console verification | Implemented / Manual |



\## Business Rules



| ID | Rule | Implementation Evidence | Verification Evidence | Status |

|---|---|---|---|---|

| AGB-RULE-001 | An object must occupy a valid location, such as a room, inventory, or supported container. | `Room.cs`, `Player.cs`, `TreasureChest.cs` | `ItemTests.cs`, `PlayerTest.cs`, `TreasureChestTests.cs` | Implemented / Automated |

| AGB-RULE-002 | TAKE and DROP transfer items between the room and player inventory. | `TakeCommand.cs`, `DropCommand.cs`, `Player.cs`, `Room.cs` | `TakeTests.cs`, `ItemTests.cs`, `PlayerTest.cs` | Implemented / Automated |

| AGB-RULE-003 | State changes persist, including item transfers, unlocked doors, defeated creatures, and enabled passages. | `Room.cs`, `Door.cs`, `Goblin.cs`, `Lever.cs`, `Player.cs` | `DoorTests.cs`, `GoblinTests.cs`, `LeverTests.cs`, `ItemTests.cs` | Implemented / Automated |

| AGB-RULE-004 | Actions that do not apply to an object or current state are rejected with feedback. | Command classes and domain classes | `CommandDispatchTests.cs`, `InputTest.cs`, `ItemUseTests.cs` | Implemented / Automated |

| AGB-RULE-005 | The same general action can have different behavior depending on the target object. | `ICommand.cs`, `IOpenable.cs`, `IInteractable.cs`, specialized item classes | `CommandDispatchTests.cs`, `InteractableTests.cs`, `TreasureChestTests.cs`, `ItemUseTests.cs` | Implemented / Automated |



\## Non-Functional Requirements



| ID | Requirement | Implementation Evidence | Verification Evidence | Status |

|---|---|---|---|---|

| AGB-NFR-001 | The application uses a text-based user interface. | `Program.cs`, console command classes | Manual console execution | Implemented / Manual |

| AGB-NFR-002 | The game provides clear feedback after commands and actions. | Command classes and `Program.cs` | Manual gameplay verification; automated command tests | Implemented / Automated + Manual |

| AGB-NFR-003 | Invalid input is handled without crashing the application. | `Program.NormalizeInput()`, command validation methods | `InputTest.cs`, `CommandDispatchTests.cs` | Implemented / Automated |

| AGB-NFR-004 | Repeatable play paths collectively demonstrate the baseline demo scenario. | Game setup and gameplay systems | Full baseline demonstration must be recorded and reviewed | Implemented / Manual Demo Evidence |

| AGB-NFR-005 | Source code and instructions are provided to build and run the application in the course environment. | Solution, project files, `README.MD` | Clone, restore, build, test, and run instructions | Implemented / Documentation |



\## Bonus Feature



| ID | Feature | Implementation Evidence | Verification Evidence | Status |

|---|---|---|---|---|

| BONUS-001 | MAP displays connected rooms, directional passages, the current room, and door states. | `MapCommand.cs`, `Program.cs`, `Room.cs` | `MapCommandTests.cs`; manual map verification | Implemented / Automated + Manual |

| BONUS-002 | MAP reflects passages created dynamically by the lever. | `MapCommand.cs`, `Lever.cs`, `Room.cs` | Manual verification: Storage to Workshop connection appears after interacting with Lever | Implemented / Manual |



\## Verification Summary



The project has been built and tested using the .NET 10 SDK.



The recorded verification results for the completed MAP bonus are:



\- Build: successful.

\- Automated tests: 105 passed, 0 failed, 0 skipped.

\- `git diff --check`: no reported whitespace errors.

\- Manual MAP verification: successful.

\- Dynamic lever passage verification: successful.

\- QUIT command: manually verified.



The baseline demo video and code walkthrough are separate submission deliverables and must be recorded and checked before final submission.



\## Notes



\- Automated test references identify relevant test classes.

\- Manual verification must be demonstrated through the running application or recorded evidence.

\- The bonus MAP feature is additional functionality and is not part of the baseline Game Bible requirements.
