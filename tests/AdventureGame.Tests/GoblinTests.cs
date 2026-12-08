
using System;
using System.IO;
using Xunit;

namespace AdventureGame.Tests;

public class GoblinTests
{
	[Theory]
	[InlineData(false)]
	[InlineData(true)]
	public void Defeat_TransitionsDirectlyToTerminalHealth(bool woundFirst)
	{
		Room room = new Room("Workshop", "A workshop.");
		Player player = new Player(room);

		if (woundFirst)
		{
			Assert.Equal(
											PlayerHealth.Wounded,
											player.ReceiveGoblinAttack());
		}

		player.Defeat();

		Assert.Equal(PlayerHealth.Defeated, player.Health);
		Assert.True(player.IsDefeated);
	}

	[Fact]
	public void GuardedMovement_WoundsThenDefeatsWithoutMoving()
	{
		Room workshop = new Room("Workshop", "A workshop.");
		Room innerHall = new Room("Inner Hall", "A narrow hall.");

		workshop.Connect(Program.EAST, innerHall);
		workshop.PlaceGoblin(new Goblin("Goblin", Program.EAST));

		Player player = new Player(workshop);

		bool firstMove = player.TryMove(
										Program.EAST,
										out string firstMessage,
										out bool firstFatalEncounter);

		Assert.False(firstMove);
		Assert.False(firstFatalEncounter);
		Assert.Contains("You are Wounded.", firstMessage);
		Assert.Equal(PlayerHealth.Wounded, player.Health);
		Assert.Same(workshop, player.CurrentRoom);
		Assert.Null(player.ReturnDirection);

		bool secondMove = player.TryMove(
										Program.EAST,
										out string secondMessage,
										out bool secondFatalEncounter);

		Assert.False(secondMove);
		Assert.True(secondFatalEncounter);
		Assert.Contains("You have been defeated.", secondMessage);
		Assert.Equal(PlayerHealth.Defeated, player.Health);
		Assert.True(player.IsDefeated);
		Assert.Same(workshop, player.CurrentRoom);
		Assert.Null(player.ReturnDirection);
	}

	[Fact]
	public void WoundedPlayer_CanLeaveThroughUnguardedExit()
	{
		Room workshop = new Room("Workshop", "A workshop.");
		Room innerHall = new Room("Inner Hall", "A narrow hall.");
		Room storage = new Room("Storage", "A storeroom.");

		workshop.Connect(Program.EAST, innerHall);
		workshop.Connect(Program.SOUTH, storage);
		workshop.PlaceGoblin(new Goblin("Goblin", Program.EAST));

		Player player = new Player(workshop);

		Assert.False(player.TryMove(
										Program.EAST,
										out _,
										out _));

		Assert.Equal(PlayerHealth.Wounded, player.Health);

		bool moved = player.TryMove(
										Program.SOUTH,
										out string message,
										out bool fatalEncounter);

		Assert.True(moved);
		Assert.False(fatalEncounter);
		Assert.Contains("You move SOUTH to Storage.", message);
		Assert.Equal(PlayerHealth.Wounded, player.Health);
		Assert.Same(storage, player.CurrentRoom);
		Assert.Equal(Program.NORTH, player.ReturnDirection);
	}

	[Fact]
	public void Placement_RejectsMissingExitAndDuplicateGuard()
	{
		Room room = new Room("Workshop", "A workshop.");
		Room eastRoom = new Room("East Room", "An eastern room.");
		Room southRoom = new Room("South Room", "A southern room.");

		room.Connect(Program.EAST, eastRoom);
		room.Connect(Program.SOUTH, southRoom);

		Assert.Throws<InvalidOperationException>(
										() => room.PlaceGoblin(
																		new Goblin("No Exit", Program.NORTH)));

		room.PlaceGoblin(
										new Goblin("First Goblin", Program.EAST));

		Assert.Throws<InvalidOperationException>(
										() => room.PlaceGoblin(
																		new Goblin("first goblin", Program.SOUTH)));

		Assert.Throws<InvalidOperationException>(
										() => room.PlaceGoblin(
																		new Goblin("Second Goblin", Program.EAST)));

		Assert.Single(room.Goblins);
	}

	[Fact]
	public void Placement_AllowsDifferentGuardsOnDistinctExits()
	{
		Room room = new Room("Workshop", "A workshop.");

		room.Connect(
										Program.EAST,
										new Room("East Room", "An eastern room."));

		room.Connect(
										Program.SOUTH,
										new Room("South Room", "A southern room."));

		Goblin eastGuard = new Goblin("East Goblin", Program.EAST);
		Goblin southGuard = new Goblin("South Goblin", Program.SOUTH);

		room.PlaceGoblin(eastGuard);
		room.PlaceGoblin(southGuard);

		Assert.Equal(2, room.Goblins.Count);
		Assert.Same(eastGuard, room.FindGuard(Program.EAST));
		Assert.Same(southGuard, room.FindGuard(Program.SOUTH));
		Assert.Same(eastGuard, room.FindGoblin("EAST GOBLIN"));
		Assert.Same(southGuard, room.FindGoblin("south goblin"));
	}

	[Fact]
	public void UnplacedGoblin_CannotAttackUntilRegistered()
	{
		Room workshop = new Room("Workshop", "A workshop.");

		workshop.Connect(
										Program.EAST,
										new Room("Inner Hall", "A narrow hall."));

		Player player = new Player(workshop);
		Goblin goblin = new Goblin("Goblin", Program.EAST);

		bool blockedBeforePlacement = goblin.TryBlockPassage(
										player,
										Program.EAST,
										out string beforeMessage,
										out bool beforeFatalEncounter);

		Assert.False(blockedBeforePlacement);
		Assert.Equal(string.Empty, beforeMessage);
		Assert.False(beforeFatalEncounter);
		Assert.Equal(PlayerHealth.Healthy, player.Health);

		workshop.PlaceGoblin(goblin);

		bool blockedAfterPlacement = goblin.TryBlockPassage(
										player,
										Program.EAST,
										out string afterMessage,
										out bool afterFatalEncounter);

		Assert.True(blockedAfterPlacement);
		Assert.Contains("You are Wounded.", afterMessage);
		Assert.False(afterFatalEncounter);
		Assert.Equal(PlayerHealth.Wounded, player.Health);
	}

	[Fact]
	public void UnlitRoom_ConcealsRegisteredGoblinFromPlayerDisplay()
	{
		Room archive = new Room(
										"Archive",
										"A dark archive.",
										false);

		archive.Connect(
										Program.EAST,
										new Room("Inner Hall", "A narrow hall."));

		archive.PlaceGoblin(
										new Goblin("Shadow Goblin", Program.EAST));

		Player player = new Player(archive);

		TextWriter originalOutput = Console.Out;

		using StringWriter output = new StringWriter();

		try
		{
			Console.SetOut(output);
			Program.ShowRoom(player);
		}
		finally
		{
			Console.SetOut(originalOutput);
		}

		string result = output.ToString();

		Assert.Contains(
										"It is dark. You cannot see the room or its contents.",
										result);

		Assert.DoesNotContain("Shadow Goblin", result);
		Assert.DoesNotContain("Creature:", result);
	}
}
