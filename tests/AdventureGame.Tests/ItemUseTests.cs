
using System;
using System.Collections.Generic;
using System.IO;
using Xunit;

namespace AdventureGame.Tests;

public class ItemUseTests
{
	[Theory]
	[InlineData("IRON SWORD", "IRON SWORD", null)]
	[InlineData("IRON SWORD ON GOBLIN", "IRON SWORD", "GOBLIN")]
	[InlineData("HEALING POTION", "HEALING POTION", null)]
	[InlineData("WEAPON ON LARGE GOBLIN", "WEAPON", "LARGE GOBLIN")]
	public void TryParseArguments_ParsesItemAndOptionalTarget(
					string input,
					string expectedItem,
					string? expectedTarget)
	{
		bool result = UseCommand.TryParseArguments(
						input,
						out string itemName,
						out string? targetName);

		Assert.True(result);
		Assert.Equal(expectedItem, itemName);
		Assert.Equal(expectedTarget, targetName);
	}

	[Theory]
	[InlineData("")]
	[InlineData("ON GOBLIN")]
	[InlineData("WEAPON ON")]
	[InlineData("WEAPON ON GOBLIN ON")]
	[InlineData("WEAPON ON GOBLIN ON ORC")]
	public void TryParseArguments_RejectsMalformedArguments(string input)
	{
		bool result = UseCommand.TryParseArguments(
						input,
						out _,
						out _);

		Assert.False(result);
	}

	[Fact]
	public void OrdinaryItem_DoesNotSupportUse()
	{
		Room room = new Room("Test Room", "A test room.");
		Player player = new Player(room);

		Item coin = new Item("Old Coin", "A tarnished coin.");

		bool result = coin.TryUse(
						player,
						null,
						out string message);

		Assert.False(result);
		Assert.Equal("You cannot use the Old Coin.", message);
	}

	[Fact]
	public void Lamp_RejectsTargetAndCanBeToggledWithoutOne()
	{
		Room room = new Room("Test Room", "A test room.");
		Player player = new Player(room);

		Lamp lamp = new Lamp("Lamp", "An old lamp.");

		bool targetedResult = lamp.TryUse(
						player,
						"GOBLIN",
						out string targetedMessage);

		Assert.False(targetedResult);
		Assert.Equal("The Lamp does not require a target.", targetedMessage);
		Assert.False(lamp.IsOn);

		bool result = lamp.TryUse(
						player,
						null,
						out string message);

		Assert.True(result);
		Assert.True(lamp.IsOn);
		Assert.Equal("The Lamp is now on.", message);
	}

	[Fact]
	public void Potion_HealsWoundedPlayerAndIsConsumed()
	{
		Room room = new Room("Workshop", "A quiet workshop.");
		Player player = new Player(room);

		Potion potion = new Potion(
						"Potion",
						"A healing potion.");

		room.PlaceItem(potion);

		Assert.True(player.TryTake("POTION", out _));

		player.ReceiveGoblinAttack();

		Assert.Equal(PlayerHealth.Wounded, player.Health);
		Assert.True(player.Carries(potion));

		bool result = potion.TryUse(
						player,
						null,
						out string message);

		Assert.True(result);
		Assert.Equal(PlayerHealth.Healthy, player.Health);
		Assert.False(player.Carries(potion));
		Assert.Equal(
						"You use the Potion and recover your health.",
						message);
	}

	[Fact]
	public void Potion_DoesNotGetConsumedWhenPlayerIsAlreadyHealthy()
	{
		Room room = new Room("Workshop", "A quiet workshop.");
		Player player = new Player(room);

		Potion potion = new Potion(
						"Potion",
						"A healing potion.");

		room.PlaceItem(potion);
		Assert.True(player.TryTake("POTION", out _));

		bool result = potion.TryUse(
						player,
						null,
						out string message);

		Assert.False(result);
		Assert.Equal(PlayerHealth.Healthy, player.Health);
		Assert.True(player.Carries(potion));
		Assert.Equal("You are already healthy.", message);
	}

	[Fact]
	public void Potion_RejectsTargetWithoutBeingConsumed()
	{
		Room room = new Room("Workshop", "A quiet workshop.");
		Player player = new Player(room);

		Potion potion = new Potion(
						"Potion",
						"A healing potion.");

		room.PlaceItem(potion);
		Assert.True(player.TryTake("POTION", out _));

		player.ReceiveGoblinAttack();

		bool result = potion.TryUse(
						player,
						"GOBLIN",
						out string message);

		Assert.False(result);
		Assert.Equal(PlayerHealth.Wounded, player.Health);
		Assert.True(player.Carries(potion));
		Assert.Equal("The Potion does not require a target.", message);
	}

	[Fact]
	public void Weapon_DefeatsGoblinInCurrentRoomAndIsNotConsumed()
	{
		Room room = new Room("Workshop", "A quiet workshop.");
		Room destination = new Room("Inner Hall", "A narrow hall.");

		room.Connect(Program.EAST, destination);

		Player player = new Player(room);

		Weapon weapon = new Weapon(
						"Weapon",
						"A sturdy weapon.");

		room.PlaceItem(weapon);
		Assert.True(player.TryTake("WEAPON", out _));

		Goblin goblin = new Goblin("Goblin", Program.EAST);
		room.PlaceGoblin(goblin);

		bool result = weapon.TryUse(
						player,
						"GOBLIN",
						out string message);

		Assert.True(result);
		Assert.Empty(room.Goblins);
		Assert.True(player.Carries(weapon));
		Assert.Equal(
						"You defeat the Goblin with the Weapon.",
						message);
	}

	[Fact]
	public void Weapon_DoesNotWorkWithoutTargetOrAgainstUnavailableGoblin()
	{
		Room room = new Room("Workshop", "A quiet workshop.");
		Room destination = new Room("Inner Hall", "A narrow hall.");

		room.Connect(Program.EAST, destination);

		Player player = new Player(room);

		Weapon weapon = new Weapon(
						"Weapon",
						"A sturdy weapon.");

		room.PlaceItem(weapon);
		Assert.True(player.TryTake("WEAPON", out _));

		bool missingTargetResult = weapon.TryUse(
						player,
						null,
						out string missingTargetMessage);

		Assert.False(missingTargetResult);
		Assert.Equal("Use the Weapon ON a target.", missingTargetMessage);
		Assert.True(player.Carries(weapon));

		bool unavailableResult = weapon.TryUse(
						player,
						"ORC",
						out string unavailableMessage);

		Assert.False(unavailableResult);
		Assert.Equal("There is no ORC here.", unavailableMessage);
		Assert.True(player.Carries(weapon));
		Assert.Empty(room.Goblins);
	}
}

[Collection("Console I/O")]
public class ItemUseIntegrationTests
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

	private static List<string> CommandsToReachWorkshopWithWeapon()
	{
		return new List<string>
								{
												"GO EAST",
												"TAKE LAMP",
												"USE LAMP",
												"GO NORTH",
												"TAKE IRON KEY",
												"GO SOUTH",
												"OPEN IRON DOOR",
												"GO EAST",
												"TAKE WEAPON",
												"GO NORTH",
												"INTERACT LEVER",
												"GO NORTH"
								};
	}

	[Fact]
	public void PotionAndWeapon_HealPlayerDefeatGoblinAndAllowMovement()
	{
		List<string> commands = CommandsToReachWorkshopWithWeapon();

		commands.AddRange(new[]
		{
												"TAKE POTION",
												"USE POTION",
												"GO EAST",
												"USE POTION",
												"USE WEAPON ON GOBLIN",
												"GO EAST",
												"QUIT"
								});

		string output = Play(commands.ToArray());

		Assert.Contains("You take the Weapon.", output);
		Assert.Contains("You take the Potion.", output);
		Assert.Contains("You are already healthy.", output);

		Assert.Contains(
						"The Goblin blocks your path and strikes you. You are Wounded.",
						output);

		Assert.Contains(
						"You use the Potion and recover your health.",
						output);

		Assert.Contains(
						"You defeat the Goblin with the Weapon.",
						output);

		Assert.Contains("You move EAST to Inner Hall.", output);
		Assert.Contains("You leave the dungeon.", output);
		Assert.DoesNotContain("The Goblin attacks again.", output);
	}

	[Fact]
	public void WeaponWithoutGoblinTarget_DoesNotDefeatOrRemoveAnything()
	{
		List<string> commands = CommandsToReachWorkshopWithWeapon();

		commands.AddRange(new[]
		{
												"USE WEAPON ON ORC",
												"USE WEAPON",
												"LOOK",
												"QUIT"
								});

		string output = Play(commands.ToArray());

		Assert.Contains("There is no ORC here.", output);
		Assert.Contains("Use the Weapon ON a target.", output);
		Assert.Contains("Creature: Goblin", output);
		Assert.DoesNotContain(
						"You defeat the Goblin with the Weapon.",
						output);

		Assert.Contains("You leave the dungeon.", output);
	}

	[Fact]
	public void GruePrecedesItemLookupAndMalformedUseStillAllowsRetreat()
	{
		string fatal = Play(
						"GO EAST",
						"TAKE LAMP",
						"USE LAMP",
						"GO NORTH",
						"USE LAMP",
						"USE WEAPON ON GOBLIN",
						"QUIT");

		Assert.Contains("The Lamp is now off.", fatal);
		Assert.Contains("A Grue devours you. You have been defeated.", fatal);
		Assert.DoesNotContain("You are not carrying WEAPON.", fatal);
		Assert.DoesNotContain("There is no GOBLIN here.", fatal);
		Assert.DoesNotContain("You leave the dungeon.", fatal);

		string malformed = Play(
						"GO EAST",
						"TAKE LAMP",
						"USE LAMP",
						"GO NORTH",
						"USE LAMP",
						"USE WEAPON ON",
						"GO SOUTH",
						"QUIT");

		Assert.Contains(
						"Use USE <object> [ON <target>].",
						malformed);

		Assert.Contains("You move SOUTH to Gallery.", malformed);
		Assert.DoesNotContain("A Grue devours you.", malformed);
		Assert.Contains("You leave the dungeon.", malformed);
	}

	[Fact]
	public void Lamp_CanBeReactivatedInDarknessWithoutGrueAttack()
	{
		string output = Play(
						"GO EAST",
						"TAKE LAMP",
						"USE LAMP",
						"GO NORTH",
						"USE LAMP",
						"USE LAMP",
						"QUIT");

		Assert.Contains("The Lamp is now off.", output);
		Assert.Contains("The Lamp is now on.", output);
		Assert.DoesNotContain("A Grue devours you.", output);
		Assert.Contains("You leave the dungeon.", output);
	}
}
