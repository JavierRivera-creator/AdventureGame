
using System;
using System.IO;
using Xunit;

namespace AdventureGame.Tests;

[CollectionDefinition("Console I/O", DisableParallelization = true)]
public class ConsoleIoCollection
{
}

[Collection("Console I/O")]
public class GrueCommandTests
{
    private static string Play(params string[] commands)
    {
        TextReader originalInput = Console.In;
        TextWriter originalOutput = Console.Out;

        using StringReader input = new StringReader(
                        string.Join(Environment.NewLine, commands));

        using StringWriter output = new StringWriter();

        try
        {
            Console.SetIn(input);
            Console.SetOut(output);

            Program.Main();
        }
        finally
        {
            Console.SetIn(originalInput);
            Console.SetOut(originalOutput);
        }

        return output.ToString();
    }

    private static string[] CommandsToReachWorkshop()
    {
        return new[]
        {
                                                "GO EAST",
                                                "TAKE LAMP",
                                                "USE LAMP",
                                                "GO NORTH",
                                                "TAKE IRON KEY",
                                                "GO SOUTH",
                                                "OPEN IRON DOOR",
                                                "GO EAST",
                                                "GO NORTH",
                                                "INTERACT LEVER",
                                                "GO NORTH"
                                };
    }

    [Fact]
    public void Grue_InterceptsUnsafeAttemptsButAllowsMalformedInputAndRetreat()
    {
        string fatalMove = Play(
                        "GO EAST",
                        "GO NORTH",
                        "GO UP",
                        "QUIT");

        Assert.Contains(
                        "A Grue devours you. You have been defeated.",
                        fatalMove);

        Assert.DoesNotContain("Unknown direction UP.", fatalMove);
        Assert.DoesNotContain("You leave the dungeon.", fatalMove);

        string safeRetreat = Play(
                        "GO EAST",
                        "GO NORTH",
                        "LOOK EXTRA",
                        "GO SOUTH",
                        "QUIT");

        Assert.Contains("LOOK takes no arguments.", safeRetreat);
        Assert.Contains("You move SOUTH to Gallery.", safeRetreat);
        Assert.DoesNotContain("A Grue devours you.", safeRetreat);
        Assert.Contains("You leave the dungeon.", safeRetreat);

        string fatalTake = Play(
                        "GO EAST",
                        "GO NORTH",
                        "TAKE BRASS TOKEN",
                        "QUIT");

        Assert.Contains(
                        "A Grue devours you. You have been defeated.",
                        fatalTake);

        Assert.DoesNotContain("You take the Brass Token.", fatalTake);
        Assert.DoesNotContain("You leave the dungeon.", fatalTake);
    }

    [Fact]
    public void InterruptedCommands_KeepTheirNarrationAndSkipNormalEffects()
    {
        string move = Play(
                        "GO EAST",
                        "GO NORTH",
                        "GO UP",
                        "QUIT");

        Assert.Contains("You rush blindly ahead", move);
        Assert.DoesNotContain("Unknown direction UP.", move);
        Assert.DoesNotContain("You leave the dungeon.", move);

        string inventory = Play(
                        "GO EAST",
                        "GO NORTH",
                        "INVENTORY",
                        "QUIT");

        Assert.Contains(
                        "You rummage through your belongings",
                        inventory);

        Assert.DoesNotContain("Inventory:", inventory);

        string take = Play(
                        "GO EAST",
                        "GO NORTH",
                        "TAKE BRASS TOKEN",
                        "QUIT");

        Assert.Contains("You reach into the blackness.", take);
        Assert.DoesNotContain("You take the Brass Token.", take);
    }

    [Fact]
    public void UnknownVerbInDarkness_IsRejectedAndRetreatStillWorks()
    {
        string output = Play(
                        "GO EAST",
                        "GO NORTH",
                        "FLY NORTH",
                        "GO SOUTH",
                        "QUIT");

        Assert.Contains(
                        "Unknown command. Use GO <direction>",
                        output);

        Assert.Contains("You move SOUTH to Gallery.", output);
        Assert.DoesNotContain("A Grue devours you.", output);
        Assert.Contains("You leave the dungeon.", output);
    }

    [Fact]
    public void Door_UnlockAndRoundTrip_PreserveKeyAndDoorState()
    {
        string output = Play(
                        "GO EAST",
                        "GO EAST",
                        "OPEN IRON DOOR",
                        "TAKE LAMP",
                        "USE LAMP",
                        "GO NORTH",
                        "TAKE IRON KEY",
                        "GO SOUTH",
                        "OPEN IRON DOOR",
                        "INVENTORY",
                        "GO EAST",
                        "GO WEST",
                        "OPEN IRON DOOR",
                        "QUIT");

        int blocked = output.IndexOf(
                        "The Iron Door is closed. You cannot pass.",
                        StringComparison.Ordinal);

        int locked = output.IndexOf(
                        "The Iron Door is locked. You need its key.",
                        StringComparison.Ordinal);

        int unlocked = output.IndexOf(
                        "You unlock and open the Iron Door.",
                        StringComparison.Ordinal);

        int entered = output.IndexOf(
                        "You move EAST to Storage.",
                        StringComparison.Ordinal);

        int returned = output.IndexOf(
                        "You move WEST to Gallery.",
                        StringComparison.Ordinal);

        int alreadyOpen = output.IndexOf(
                        "The Iron Door is already open.",
                        StringComparison.Ordinal);

        Assert.True(blocked >= 0);
        Assert.True(locked > blocked);
        Assert.True(unlocked > locked);
        Assert.True(entered > unlocked);
        Assert.True(returned > entered);
        Assert.True(alreadyOpen > returned);

        Assert.Contains(
                        "  - Iron Key: A cold iron key with a square bow.",
                        output);

        Assert.DoesNotContain("A Grue devours you.", output);
        Assert.Contains("You leave the dungeon.", output);
    }

    [Fact]
    public void Open_GruePrecedesLookupButMalformedOpenIsSafe()
    {
        string fatal = Play(
                        "GO EAST",
                        "GO NORTH",
                        "OPEN MICROPHONE",
                        "QUIT");

        Assert.Contains("A Grue devours you.", fatal);
        Assert.DoesNotContain(
                        "There is no MICROPHONE to open",
                        fatal);

        Assert.DoesNotContain("You leave the dungeon.", fatal);

        string namedDoor = Play(
                        "GO EAST",
                        "GO NORTH",
                        "OPEN IRON DOOR",
                        "QUIT");

        Assert.Contains("A Grue devours you.", namedDoor);
        Assert.DoesNotContain("The Iron Door is locked.", namedDoor);

        Assert.DoesNotContain(
                        "There is no IRON DOOR to open",
                        namedDoor);

        string malformed = Play(
                        "GO EAST",
                        "GO NORTH",
                        "OPEN",
                        "GO SOUTH",
                        "QUIT");

        Assert.Contains(
                        "Use OPEN followed by an object name.",
                        malformed);

        Assert.Contains("You move SOUTH to Gallery.", malformed);
        Assert.DoesNotContain("A Grue devours you.", malformed);
        Assert.Contains("You leave the dungeon.", malformed);
    }

    [Fact]
    public void Lever_PassageAppearsOnlyAfterInteractionAndPersists()
    {
        string output = Play(
                        "GO EAST",
                        "TAKE LAMP",
                        "USE LAMP",
                        "GO NORTH",
                        "TAKE IRON KEY",
                        "GO SOUTH",
                        "OPEN IRON DOOR",
                        "GO EAST",
                        "GO NORTH",
                        "INTERACT LEVER",
                        "LOOK",
                        "GO NORTH",
                        "GO SOUTH",
                        "INTERACT LEVER",
                        "GO WEST",
                        "INVENTORY",
                        "GO EAST",
                        "LOOK",
                        "QUIT");

        int missing = output.IndexOf(
                        "There is no exit NORTH from Storage.",
                        StringComparison.Ordinal);

        int opened = output.IndexOf(
                        "You pull the Lever. A new passage opens to the NORTH.",
                        StringComparison.Ordinal);

        int entered = output.IndexOf(
                        "You move NORTH to Workshop.",
                        StringComparison.Ordinal);

        int returned = output.IndexOf(
                        "You move SOUTH to Storage.",
                        StringComparison.Ordinal);

        int repeated = output.IndexOf(
                        "The Lever has already opened the passage.",
                        StringComparison.Ordinal);

        Assert.True(missing >= 0);
        Assert.True(opened > missing);
        Assert.True(entered > opened);
        Assert.True(returned > entered);
        Assert.True(repeated > returned);

        int crossedDoor = output.IndexOf(
                        "You move WEST to Gallery.",
                        repeated,
                        StringComparison.Ordinal);

        Assert.True(crossedDoor > repeated);

        int openDoor = output.IndexOf(
                        "  EAST door: Iron Door (open)",
                        crossedDoor,
                        StringComparison.Ordinal);

        Assert.True(openDoor > crossedDoor);

        int keyCarried = output.IndexOf(
                        "  - Iron Key: A cold iron key with a square bow.",
                        crossedDoor,
                        StringComparison.Ordinal);

        Assert.True(keyCarried > openDoor);

        int reenteredStorage = output.IndexOf(
                        "You move EAST to Storage.",
                        keyCarried,
                        StringComparison.Ordinal);

        Assert.True(reenteredStorage > keyCarried);

        Assert.Contains("Mechanism: Lever (inactive)", output);
        Assert.Contains("Mechanism: Lever (activated)", output);
        Assert.Contains("NORTH: Workshop", output);
        Assert.DoesNotContain("A Grue devours you.", output);
        Assert.Contains("You leave the dungeon.", output);
    }

    [Fact]
    public void Interact_MalformedIsSafeButWellFormedIsFatalInDarkness()
    {
        string fatal = Play(
                        "GO EAST",
                        "GO NORTH",
                        "INTERACT LEVER",
                        "QUIT");

        Assert.Contains("A Grue devours you.", fatal);

        Assert.DoesNotContain(
                        "You cannot interact with LEVER here.",
                        fatal);

        Assert.DoesNotContain("You pull the Lever.", fatal);
        Assert.DoesNotContain("You leave the dungeon.", fatal);

        string unavailable = Play(
                        "GO EAST",
                        "GO NORTH",
                        "INTERACT MICROPHONE",
                        "QUIT");

        Assert.Contains("A Grue devours you.", unavailable);

        Assert.DoesNotContain(
                        "You cannot interact with MICROPHONE here.",
                        unavailable);

        string malformed = Play(
                        "GO EAST",
                        "GO NORTH",
                        "INTERACT",
                        "GO SOUTH",
                        "QUIT");

        Assert.Contains(
                        "Use INTERACT followed by an object name.",
                        malformed);

        Assert.Contains("You move SOUTH to Gallery.", malformed);
        Assert.DoesNotContain("A Grue devours you.", malformed);
        Assert.Contains("You leave the dungeon.", malformed);
    }

    [Fact]
    public void Goblin_TwoGuardedAttemptsWoundThenEndTheSession()
    {
        string[] route = CommandsToReachWorkshop();

        string output = Play(
                        route[0],
                        route[1],
                        route[2],
                        route[3],
                        route[4],
                        route[5],
                        route[6],
                        route[7],
                        route[8],
                        route[9],
                        route[10],
                        "GO EAST",
                        "GO EAST",
                        "QUIT");

        Assert.Contains("Creature: Goblin", output);
        Assert.Contains(
                        "The Goblin blocks your path and strikes you. You are Wounded.",
                        output);

        string fatalMessage =
                        "The Goblin attacks again. You have been defeated.";

        int fatalIndex = output.IndexOf(
                        fatalMessage,
                        StringComparison.Ordinal);

        Assert.True(fatalIndex >= 0);

        Assert.DoesNotContain(
                        "You remain in Workshop.",
                        output.Substring(fatalIndex));

        Assert.DoesNotContain("You leave the dungeon.", output);
    }

    [Fact]
    public void Goblin_WoundThenSouthRetreatDoesNotDefeat()
    {
        string[] route = CommandsToReachWorkshop();

        string output = Play(
                        route[0],
                        route[1],
                        route[2],
                        route[3],
                        route[4],
                        route[5],
                        route[6],
                        route[7],
                        route[8],
                        route[9],
                        route[10],
                        "GO EAST",
                        "GO SOUTH",
                        "QUIT");

        Assert.Contains(
                        "The Goblin blocks your path and strikes you. You are Wounded.",
                        output);

        Assert.Contains("You remain in Workshop.", output);
        Assert.Contains("You move SOUTH to Storage.", output);
        Assert.DoesNotContain(
                        "The Goblin attacks again.",
                        output);

        Assert.DoesNotContain("A Grue devours you.", output);
        Assert.Contains("You leave the dungeon.", output);
    }

    [Fact]
    public void Goblin_LookAndInventoryDoNotTriggerAnAttack()
    {
        string[] route = CommandsToReachWorkshop();

        string output = Play(
                        route[0],
                        route[1],
                        route[2],
                        route[3],
                        route[4],
                        route[5],
                        route[6],
                        route[7],
                        route[8],
                        route[9],
                        route[10],
                        "LOOK",
                        "INVENTORY",
                        "GO EAST",
                        "QUIT");

        Assert.Contains("Creature: Goblin", output);
        Assert.Contains("Inventory:", output);

        Assert.Contains(
                        "The Goblin blocks your path and strikes you. You are Wounded.",
                        output);

        Assert.DoesNotContain(
                        "The Goblin attacks again.",
                        output);

        Assert.DoesNotContain("A Grue devours you.", output);
        Assert.Contains("You leave the dungeon.", output);
    }

    [Fact]
    public void Treasure_VictoryOccursOnlyAfterPlayerTakesIt()
    {
        string output = Play(
                        "GO EAST",
                        "TAKE LAMP",
                        "USE LAMP",
                        "GO NORTH",
                        "TAKE IRON KEY",
                        "GO SOUTH",
                        "OPEN IRON DOOR",
                        "GO EAST",
                        "TAKE WEAPON",
                        "INTERACT LEVER",
                        "GO NORTH",
                        "USE WEAPON ON GOBLIN",
                        "GO EAST",
                        "OPEN TREASURE CHEST",
                        "TAKE CHEST KEY",
                        "OPEN TREASURE CHEST",
                        "LOOK",
                        "TAKE TREASURE");

        int locked = output.IndexOf(
                        "The Treasure Chest is locked. You need its key.",
                        StringComparison.Ordinal);

        int opened = output.IndexOf(
                        "You unlock and open the Treasure Chest.",
                        StringComparison.Ordinal);

        int treasureVisible = output.IndexOf(
                        "Items: Treasure",
                        opened,
                        StringComparison.Ordinal);

        int taken = output.IndexOf(
                        "You take the Treasure.",
                        StringComparison.Ordinal);

        int victory = output.IndexOf(
                        "You have recovered the Treasure. Victory!",
                        StringComparison.Ordinal);

        Assert.True(locked >= 0);
        Assert.True(opened > locked);
        Assert.True(treasureVisible > opened);
        Assert.True(taken > treasureVisible);
        Assert.True(victory > taken);

        Assert.DoesNotContain(
                        "You have recovered the Treasure. Victory!",
                        output.Substring(0, taken));

        Assert.DoesNotContain("A Grue devours you.", output);
        Assert.DoesNotContain("You leave the dungeon.", output);
    }

    [Fact]
    public void Grue_PreventsTreasureInteractionInDarkness()
    {
        string output = Play(
                        "GO EAST",
                        "GO NORTH",
                        "TAKE CHEST KEY",
                        "QUIT");

        Assert.Contains(
                        "A Grue devours you. You have been defeated.",
                        output);

        Assert.DoesNotContain(
                        "There is no CHEST KEY in Archive.",
                        output);

        Assert.DoesNotContain(
                        "You take the Chest Key.",
                        output);

        Assert.DoesNotContain("You leave the dungeon.", output);
    }
}
