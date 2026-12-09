
using AdventureGame;
using System.Collections.Generic;
using System.Linq;

public class Program
{
    public const string NORTH = "NORTH";
    public const string SOUTH = "SOUTH";
    public const string EAST = "EAST";
    public const string WEST = "WEST";

    public const string QUIT = "QUIT";
    public const string GO = "GO";
    public const string LOOK = "LOOK";
    public const string TAKE = "TAKE";
    public const string DROP = "DROP";
    public const string INVENTORY = "INVENTORY";
    public const string USE = "USE";
    public const string OPEN = "OPEN";
    public const string INTERACT = ICommand.INTERACT;

    public static void Main()
    {
        Room entrance = new Room(
                        "Entrance",
                        "A dry stone chamber with daylight spilling through the doorway.");

        Room gallery = new Room(
                        "Gallery",
                        "A long gallery lined with faded banners.");

        Room archive = new Room(
                        "Archive",
                        "An archive whose shelves hold dust-covered chronicles.",
                        false);

        Room storage = new Room(
                        "Storage",
                        "A small storeroom with stacked wooden crates.");

        Room workshop = new Room(
                        "Workshop",
                        "A quiet workshop lined with tools and benches.");

        Room innerHall = new Room(
                        "Inner Hall",
                        "A narrow hall beyond the workshop.");

        entrance.Connect(EAST, gallery);
        gallery.Connect(NORTH, archive);
        gallery.Connect(EAST, storage);
        workshop.Connect(EAST, innerHall);

        Item oldCoin = new Item(
                        "Old Coin",
                        "A tarnished coin stamped with a forgotten crest.");

        Item copperRing = new Item(
                        "Copper Ring",
                        "A small ring with a dull copper finish.");

        Item brassToken = new Item(
                        "Brass Token",
                        "A square brass token etched with a small tower.");

        Lamp lamp = new Lamp(
                        "Lamp",
                        "An old lamp with a sturdy metal handle.");

        Item ironKey = new Item(
                        "Iron Key",
                        "A cold iron key with a square bow.");

        Item chestKey = new Item(
                        "Chest Key",
                        "A small key designed to unlock the Treasure Chest.");

        Item treasure = new Item(
                        "Treasure",
                        "A valuable treasure recovered from the dungeon.");

        TreasureChest treasureChest = new TreasureChest(
                        "Treasure Chest",
                        chestKey,
                        treasure);

        Potion potion = new Potion(
                        "Potion",
                        "A healing potion that restores the player's health.");

        Weapon weapon = new Weapon(
                        "Weapon",
                        "A sturdy weapon capable of defeating a Goblin.");

        Door ironDoor = new Door("Iron Door", ironKey);

        gallery.PlaceItem(oldCoin);
        gallery.PlaceItem(copperRing);
        gallery.PlaceItem(lamp);

        archive.PlaceItem(brassToken);
        archive.PlaceItem(ironKey);

        storage.PlaceItem(weapon);
        workshop.PlaceItem(potion);

        innerHall.PlaceItem(chestKey);
        innerHall.PlaceChest(treasureChest);

        gallery.AttachDoor(EAST, ironDoor);

        Lever lever = new Lever(
                        "Lever",
                        storage,
                        workshop,
                        NORTH);

        storage.PlaceInteractable(lever);

        Goblin goblin = new Goblin("Goblin", EAST);
        workshop.PlaceGoblin(goblin);

        Player player = new Player(entrance);

        IReadOnlyList<ICommand> commands = new ICommand[]
        {
                                                new GoCommand(),
                                                new LookCommand(),
                                                new TakeCommand(),
                                                new DropCommand(),
                                                new InventoryCommand(),
                                                new UseCommand(),
                                                new OpenCommand(),
                                                new InteractCommand()
        };

        Console.WriteLine("Adventure Game — Specialized Item Use");

        Console.WriteLine(
                        $"Commands: {GO} <direction>, {LOOK}, {TAKE} <item name>, " +
                        $"{DROP} <item name>, {USE} <object> [ON <target>], " +
                        $"{OPEN} <object name>, {INTERACT} <object name>, " +
                        $"{INVENTORY}, {QUIT}.");

        ShowRoom(player);

        while (true)
        {
            Console.Write("> ");

            string normalized = NormalizeInput(Console.ReadLine());

            if (normalized.Length == 0)
            {
                Console.WriteLine(
                                $"Enter {GO} <direction>, {LOOK}, {TAKE} <item name>, " +
                                $"{DROP} <item name>, {USE} <object> [ON <target>], " +
                                $"{OPEN} <object name>, {INTERACT} <object name>, " +
                                $"{INVENTORY}, or {QUIT}.");

                continue;
            }

            string[] words = normalized.Split(
                            (char[]?)null,
                            StringSplitOptions.RemoveEmptyEntries);

            string verb = words[0];

            string target = words.Length > 1
                            ? string.Join(" ", words, 1, words.Length - 1)
                            : "";

            if (verb == QUIT)
            {
                if (words.Length != 1)
                {
                    Console.WriteLine($"{QUIT} takes no arguments.");
                    continue;
                }

                Console.WriteLine("You leave the dungeon.");
                break;
            }

            ICommand? selected = FindCommand(verb, commands);

            if (selected is null)
            {
                Console.WriteLine(
                                $"Unknown command. Use {GO} <direction>, {LOOK}, " +
                                $"{TAKE} <item name>, {DROP} <item name>, " +
                                $"{USE} <object> [ON <target>], " +
                                $"{OPEN} <object name>, {INTERACT} <object name>, " +
                                $"{INVENTORY}, or {QUIT}.");

                continue;
            }

            if (!selected.HasValidArguments(words, out string syntaxMessage))
            {
                Console.WriteLine(syntaxMessage);
                continue;
            }

            bool safeRetreat =
                            verb == GO &&
                            target == player.ReturnDirection;

            bool safeLampReactivation =
                            verb == USE &&
                            UseCommand.TryParseArguments(
                                            target,
                                            out string itemName,
                                            out string? targetName) &&
                            targetName is null &&
                            player.FindItem(itemName) is Lamp p_lamp &&
                            !p_lamp.IsOn;

            bool interrupted = false;

            if (!HasLight(player) &&
                            !safeRetreat &&
                            !safeLampReactivation)
            {
                Console.WriteLine(selected.DescribeInterruptedAttempt());

                Console.WriteLine(
                                "A Grue devours you. You have been defeated.");

                player.Defeat();
                interrupted = true;
            }

            if (!interrupted)
            {
                selected.Execute(player, target);
            }

            if (player.IsDefeated)
            {
                break;
            }

            if (player.Carries(treasure))
            {
                Console.WriteLine(
                                "You have recovered the Treasure. Victory!");

                break;
            }
        }
    }

    private static ICommand? FindCommand(
                    string verb,
                    IReadOnlyList<ICommand> commands)
    {
        foreach (ICommand candidate in commands)
        {
            if (candidate.Verb == verb)
            {
                return candidate;
            }
        }

        return null;
    }

    public static void ShowInventory(Player player)
    {
        if (player.Inventory.Count == 0)
        {
            Console.WriteLine("Inventory: (empty)");
            return;
        }

        Console.WriteLine("Inventory:");

        foreach (Item item in player.Inventory)
        {
            Console.WriteLine(
                            $"  - {item.Name}: {item.Description}");
        }
    }

    public static string NormalizeInput(string? input)
    {
        return input?.Trim().ToUpperInvariant() ?? QUIT;
    }

    public static bool HasLight(Player player)
    {
        if (player.CurrentRoom.IsLit)
        {
            return true;
        }

        bool roomHasActiveLamp = player.CurrentRoom.Items
                        .OfType<Lamp>()
                        .Any(lamp => lamp.IsOn);

        bool inventoryHasActiveLamp = player.Inventory
                        .OfType<Lamp>()
                        .Any(lamp => lamp.IsOn);

        return roomHasActiveLamp || inventoryHasActiveLamp;
    }

    public static void ShowRoom(Player player)
    {
        if (!HasLight(player))
        {
            Console.WriteLine(
                            "It is dark. You cannot see the room or its contents.");

            return;
        }

        Room room = player.CurrentRoom;

        Console.WriteLine($"{room.Name}: {room.Description}");
        Console.WriteLine($"  {NORTH}: {room.North?.Name ?? "(none)"}");
        Console.WriteLine($"  {SOUTH}: {room.South?.Name ?? "(none)"}");
        Console.WriteLine($"  {EAST}: {room.East?.Name ?? "(none)"}");
        Console.WriteLine($"  {WEST}: {room.West?.Name ?? "(none)"}");

        if (room.Items.Count == 0)
        {
            Console.WriteLine("  Items: (none)");
        }
        else
        {
            string itemList = string.Join(
                            ", ",
                            room.Items.Select(item => item.Name));

            Console.WriteLine($"  Items: {itemList}");
        }

        if (room.Chest is not null)
        {
            string chestState = room.Chest.IsOpen
                            ? "open"
                            : room.Chest.IsLocked
                                            ? "locked"
                                            : "closed";

            Console.WriteLine(
                            $"  Chest: {room.Chest.Name} ({chestState})");
        }

        foreach (string direction in new[] { NORTH, SOUTH, EAST, WEST })
        {
            Door? door = room.GetDoor(direction);

            if (door is not null)
            {
                string state = door.IsOpen
                                ? "open"
                                : door.IsLocked
                                                ? "locked"
                                                : "closed";

                Console.WriteLine(
                                $"  {direction} door: {door.Name} ({state})");
            }
        }

        foreach (IInteractable interactable in room.Interactables)
        {
            Console.WriteLine(
                            $"  Mechanism: {interactable.Name} ({interactable.Status})");
        }

        foreach (Goblin currentGoblin in room.Goblins)
        {
            Console.WriteLine(
                            $"  Creature: {currentGoblin.Name}");
        }
    }

    public static void PreviewExit(Room fromRoom, string direction)
    {
        if (direction != NORTH &&
                        direction != SOUTH &&
                        direction != EAST &&
                        direction != WEST)
        {
            Console.WriteLine(
                            $"Unknown direction. Choose {NORTH}, {SOUTH}, {EAST}, or {WEST}.");

            return;
        }

        if (!fromRoom.IsLit)
        {
            Console.WriteLine(
                            "It is dark. You cannot inspect the passage.");

            return;
        }

        Room? neighbor = fromRoom.GetNeighbor(direction);

        if (neighbor is null)
        {
            Console.WriteLine(
                            $"There is no connected room {direction} of {fromRoom.Name}.");

            return;
        }

        Door? door = fromRoom.GetDoor(direction);

        if (door is not null && !door.IsOpen)
        {
            Console.WriteLine(
                            $"The {door.Name} blocks the passage {direction} from {fromRoom.Name}.");

            return;
        }

        if (!neighbor.IsLit)
        {
            Console.WriteLine(
                            $"The passage {direction} leads into darkness.");

            return;
        }

        Console.WriteLine(
                        $"Connected room {direction} of {fromRoom.Name}: {neighbor.Name}");

        Console.WriteLine($"Description: {neighbor.Description}");
    }
}
