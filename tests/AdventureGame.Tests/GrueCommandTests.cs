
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
}
