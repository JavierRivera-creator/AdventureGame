
using AdventureGame;
using static Program;
using Xunit;

namespace AdventureGame.Tests;

public class TakeTests
{
	[Fact]
	public void TryTake_CanTakeItemsFromDifferentRooms()
	{
		var (entrance, gallery, archive) = RoomTests.CreateDungeon();

		Item coin = new Item("Old Coin", "An old coin.");
		Item token = new Item("Brass Token", "A brass token.");

		gallery.PlaceItem(coin);
		archive.PlaceItem(token);

		Player player = new Player(entrance);

		Assert.True(player.TryMove(EAST, out _));
		Assert.True(player.TryTake("Old Coin", out _));
		Assert.Same(coin, player.Inventory[0]);

		Assert.True(player.TryMove(NORTH, out _));
		Assert.True(player.TryTake("Brass Token", out _));
		Assert.Same(token, player.Inventory[1]);

		Assert.Empty(gallery.Items);
		Assert.Empty(archive.Items);
	}

	[Fact]
	public void TryTake_WithDuplicateNamesTakesFirstReference()
	{
		Room room = new Room("Gallery", "A gallery.");

		Item first = new Item("Old Coin", "First coin.");
		Item second = new Item("Old Coin", "Second coin.");

		room.PlaceItem(first);
		room.PlaceItem(second);

		Player player = new Player(room);

		Assert.True(player.TryTake("Old Coin", out _));

		Assert.Same(first, player.Inventory[0]);
		Assert.Same(second, room.Items[0]);
	}

	[Fact]
	public void TryDrop_TravelAndRetake_PreservesSameReference()
	{
		var (entrance, gallery, archive) = RoomTests.CreateDungeon();

		Item coin = new Item("Old Coin", "An old coin.");
		gallery.PlaceItem(coin);

		Player player = new Player(entrance);

		Assert.True(player.TryMove(EAST, out _));
		Assert.True(player.TryTake("Old Coin", out _));
		Assert.True(player.TryMove(WEST, out _));

		Assert.True(player.TryMove(EAST, out _));
		Assert.True(player.TryDrop("Old Coin", out _));

		Assert.Same(coin, gallery.Items[0]);
		Assert.Empty(player.Inventory);

		Assert.True(player.TryMove(WEST, out _));
		Assert.True(player.TryMove(EAST, out _));
		Assert.True(player.TryTake("Old Coin", out _));

		Assert.Same(coin, player.Inventory[0]);
	}

	[Fact]
	public void TryTake_RejectsMissingOrInvalidRequests()
	{
		Room room = new Room("Gallery", "A gallery.");
		Player player = new Player(room);

		Assert.False(player.TryTake("Old Coin", out _));
		Assert.False(player.TryTake("", out _));
		Assert.False(player.TryTake(null!, out _));

		Assert.Empty(player.Inventory);
		Assert.Empty(room.Items);
	}

	[Fact]
	public void TryDrop_RejectsItemsNotInInventory()
	{
		Room room = new Room("Gallery", "A gallery.");
		Player player = new Player(room);

		Assert.False(player.TryDrop("Old Coin", out _));
		Assert.False(player.TryDrop("", out _));
		Assert.False(player.TryDrop(null!, out _));

		Assert.Empty(player.Inventory);
		Assert.Empty(room.Items);
	}

	[Fact]
	public void RetainedReadOnlyViews_ReflectInventoryChanges()
	{
		Room room = new Room("Gallery", "A gallery.");
		Item coin = new Item("Old Coin", "An old coin.");

		room.PlaceItem(coin);

		Player player = new Player(room);

		IReadOnlyList<Item> roomView = room.Items;
		IReadOnlyList<Item> inventoryView = player.Inventory;

		Assert.True(player.TryTake("Old Coin", out _));

		Assert.Empty(roomView);
		Assert.Single(inventoryView);
		Assert.Same(coin, inventoryView[0]);
	}
}
