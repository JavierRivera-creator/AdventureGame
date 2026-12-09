
using AdventureGame;
using Xunit;

namespace AdventureGame.Tests;

public class TreasureChestTests
{
    [Fact]
    public void Constructor_CreatesLockedAndClosedChestContainingTreasure()
    {
        Item key = new Item("Chest Key", "A small key.");
        Item treasure = new Item("Treasure", "A valuable treasure.");

        TreasureChest chest =
                        new TreasureChest("Treasure Chest", key, treasure);

        Assert.Equal("Treasure Chest", chest.Name);
        Assert.True(chest.IsLocked);
        Assert.False(chest.IsOpen);
        Assert.Same(treasure, chest.ContainedTreasure);
    }

    [Fact]
    public void TryOpen_WithoutKeyKeepsChestLockedAndTreasureInside()
    {
        Room room = new Room("Inner Hall", "A narrow hall.");
        Item key = new Item("Chest Key", "The correct key.");
        Item treasure = new Item("Treasure", "A valuable treasure.");

        TreasureChest chest =
                        new TreasureChest("Treasure Chest", key, treasure);

        room.PlaceChest(chest);

        Player player = new Player(room);

        bool result = chest.TryOpen(player, out string message);

        Assert.False(result);
        Assert.Contains("locked", message);
        Assert.True(chest.IsLocked);
        Assert.False(chest.IsOpen);
        Assert.Same(treasure, chest.ContainedTreasure);
        Assert.Null(room.FindItem("Treasure"));
    }

    [Fact]
    public void TryOpen_IronKeyDoesNotUnlockTreasureChest()
    {
        Room room = new Room("Inner Hall", "A narrow hall.");

        Item ironKey = new Item("Iron Key", "A cold iron key.");
        Item chestKey = new Item("Chest Key", "The correct key.");
        Item treasure = new Item("Treasure", "A valuable treasure.");

        TreasureChest chest =
                        new TreasureChest("Treasure Chest", chestKey, treasure);

        room.PlaceChest(chest);
        room.PlaceItem(ironKey);

        Player player = new Player(room);

        Assert.True(player.TryTake("Iron Key", out _));

        bool result = chest.TryOpen(player, out string message);

        Assert.False(result);
        Assert.Contains("locked", message);
        Assert.True(chest.IsLocked);
        Assert.False(chest.IsOpen);
        Assert.Same(treasure, chest.ContainedTreasure);
        Assert.Null(room.FindItem("Treasure"));
    }

    [Fact]
    public void TryOpen_WithCorrectKeyReleasesSameTreasureIntoRoom()
    {
        Room room = new Room("Inner Hall", "A narrow hall.");

        Item key = new Item("Chest Key", "The correct key.");
        Item treasure = new Item("Treasure", "A valuable treasure.");

        TreasureChest chest =
                        new TreasureChest("Treasure Chest", key, treasure);

        room.PlaceChest(chest);
        room.PlaceItem(key);

        Player player = new Player(room);

        Assert.True(player.TryTake("Chest Key", out _));

        bool result = chest.TryOpen(player, out string message);

        Assert.True(result);
        Assert.Contains("unlock and open", message);
        Assert.False(chest.IsLocked);
        Assert.True(chest.IsOpen);
        Assert.Null(chest.ContainedTreasure);
        Assert.Same(treasure, room.FindItem("Treasure"));
    }

    [Fact]
    public void TryOpen_AfterOpeningDoesNotReleaseTreasureAgain()
    {
        Room room = new Room("Inner Hall", "A narrow hall.");

        Item key = new Item("Chest Key", "The correct key.");
        Item treasure = new Item("Treasure", "A valuable treasure.");

        TreasureChest chest =
                        new TreasureChest("Treasure Chest", key, treasure);

        room.PlaceChest(chest);
        room.PlaceItem(key);

        Player player = new Player(room);

        Assert.True(player.TryTake("Chest Key", out _));
        Assert.True(chest.TryOpen(player, out _));

        bool secondResult =
                        chest.TryOpen(player, out string secondMessage);

        Assert.False(secondResult);
        Assert.Contains("already open", secondMessage);
        Assert.True(chest.IsOpen);
        Assert.Null(chest.ContainedTreasure);
        Assert.Same(treasure, room.FindItem("Treasure"));

        Assert.Single(
                        room.Items,
                        item => ReferenceEquals(item, treasure));
    }

    [Fact]
    public void ReleasedTreasure_CanBeTakenAndPreservesObjectIdentity()
    {
        Room room = new Room("Inner Hall", "A narrow hall.");

        Item key = new Item("Chest Key", "The correct key.");
        Item treasure = new Item("Treasure", "A valuable treasure.");

        TreasureChest chest =
                        new TreasureChest("Treasure Chest", key, treasure);

        room.PlaceChest(chest);
        room.PlaceItem(key);

        Player player = new Player(room);

        Assert.True(player.TryTake("Chest Key", out _));
        Assert.True(chest.TryOpen(player, out _));

        Assert.True(player.TryTake("Treasure", out string message));

        Assert.Equal("You take the Treasure.", message);
        Assert.True(player.Carries(treasure));
        Assert.DoesNotContain(
                        room.Items,
                        item => ReferenceEquals(item, treasure));
    }
}
