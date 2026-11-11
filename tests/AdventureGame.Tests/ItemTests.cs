
using AdventureGame;
using Xunit;

namespace AdventureGame.Tests;

public class ItemTests
{
	[Fact]
	public void Item_CreatesDistinctObjects()
	{
		Item first = new Item("Old Coin", "An old coin.");
		Item second = new Item("Old Coin", "An old coin.");

		Assert.NotSame(first, second);
		Assert.Equal(first.Name, second.Name);
	}

	[Theory]
	[InlineData("")]
	[InlineData(" ")]
	[InlineData("   ")]
	[InlineData(null)]
	public void Item_RejectsBlankNames(string? name)
	{
		Assert.Throws<ArgumentException>(
				() => new Item(name!, "An item description.")
		);
	}

	[Fact]
	public void Room_PreservesItemReferences()
	{
		Room room = new Room("Gallery", "A gallery.");
		Item item = new Item("Old Coin", "An old coin.");

		room.PlaceItem(item);

		Assert.Same(item, room.Items[0]);
	}

	[Fact]
	public void Room_RejectsPlacingSameItemTwice()
	{
		Room room = new Room("Gallery", "A gallery.");
		Item item = new Item("Old Coin", "An old coin.");

		room.PlaceItem(item);

		Assert.Throws<InvalidOperationException>(
				() => room.PlaceItem(item)
		);
	}

	[Fact]
	public void Room_ItemsCollectionIsReadOnly()
	{
		Room room = new Room("Gallery", "A gallery.");
		Item item = new Item("Old Coin", "An old coin.");

		room.PlaceItem(item);

		IList<Item> items = (IList<Item>)room.Items;

		Assert.Throws<NotSupportedException>(
				() => items.Add(new Item("Ring", "A copper ring."))
		);
	}
}
