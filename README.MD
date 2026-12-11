

\# Adventure Game



A console-based dungeon adventure game developed in C# using object-oriented programming and .NET 10.



The player explores interconnected rooms, collects and uses items, solves mechanisms, encounters creatures, and attempts to recover the dungeon's treasure.



\## Requirements



\- .NET 10 SDK

\- Git

\- Windows, macOS, or Linux terminal



\## Getting Started



\### 1. Clone the repository



```bash

git clone https://github.com/JavierRivera-creator/AdventureGame.git

cd AdventureGame

```



\### 2. Restore dependencies



```bash

dotnet restore AdventureGame.slnx

```



\### 3. Build the solution



```bash

dotnet build AdventureGame.slnx

```



\### 4. Run the automated tests



```bash

dotnet test AdventureGame.slnx

```



\### 5. Start the game



```bash

dotnet run --project src/AdventureGame/AdventureGame.csproj

```



\## Gameplay



The game is controlled through text commands. Commands are case-insensitive.



| Command | Description |

|---|---|

| `GO <direction>` | Move NORTH, SOUTH, EAST, or WEST. |

| `LOOK` | Inspect the current room. |

| `TAKE <item name>` | Pick up an item in the current room. |

| `DROP <item name>` | Drop an item from the inventory. |

| `USE <object>` | Use a carried item. |

| `USE <object> ON <target>` | Use an item on a specified target, when supported. |

| `OPEN <object name>` | Open or unlock a door or container. |

| `INTERACT <object name>` | Interact with a mechanism, such as a lever. |

| `INVENTORY` | Display carried items. |

| `MAP` | Display all rooms connected to the current room. |

| `QUIT` | Exit the game. |



\## Game Features



\- Interconnected dungeon rooms and directional movement.

\- Room descriptions and visible objects.

\- Dark rooms and lamp-based illumination.

\- A Grue hazard that punishes unsafe actions in darkness.

\- Item collection, inventory management, and item use.

\- Healing potions and weapons.

\- Locked doors and treasure containers.

\- Levers that create new passages.

\- Goblin encounters and guarded exits.

\- A treasure recovery victory condition.

\- Input validation and command dispatch through `ICommand`.



\## Bonus Feature: MAP



The additional `MAP` command displays the rooms reachable from the player's current room.



The map:

\- Traverses the existing room connections.

\- Marks the player's current room.

\- Displays directional connections.

\- Shows whether a connected door is open, closed, or locked.

\- Reflects passages created dynamically by mechanisms such as the lever.



The map uses the existing room connections and does not require a separate hard-coded dungeon layout.



\## Project Structure



```text

AdventureGame/

├── AdventureGame.slnx

├── README.MD

├── RTM.MD

├── src/

│   └── AdventureGame/

│       ├── AdventureGame.csproj

│       ├── Program.cs

│       ├── ICommand.cs

│       ├── GoCommand.cs

│       ├── LookCommand.cs

│       ├── TakeCommand.cs

│       ├── DropCommand.cs

│       ├── InventoryCommand.cs

│       ├── UseCommand.cs

│       ├── OpenCommand.cs

│       ├── InteractCommand.cs

│       ├── MapCommand.cs

│       └── Domain classes

└── tests/

&#x20;   └── AdventureGame.Tests/

&#x20;       ├── AdventureGame.Tests.csproj

&#x20;       └── Automated test classes

```



\## Testing



The solution includes an automated xUnit test project.



Run all tests from the repository root:



```bash

dotnet test AdventureGame.slnx

```



The test suite covers room connections, commands, player behavior, items, darkness, creatures, doors, levers, interactable objects, and treasure containers.



\## Technical Overview



\- Language: C#

\- Framework: .NET 10

\- Application type: Console application

\- Testing framework: xUnit

\- Architecture: Object-oriented design with command classes implementing `ICommand`



\## Repository



\[AdventureGame on GitHub](https://github.com/JavierRivera-creator/AdventureGame)
