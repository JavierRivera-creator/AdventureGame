
using AdventureGame;
using Xunit;

namespace AdventureGame.Tests;

[Collection("Console I/O")]
public class MapCommandTests
{
	[Fact]
	public void MapCommand_ExecutesThroughInterface()
	{
		Room entrance = new Room("Entrance", "A lit entrance.");
		Room gallery = new Room("Gallery", "A lit gallery.");
		Room archive = new Room("Archive", "A dark archive.", false);

		entrance.Connect(Program.EAST, gallery);
		gallery.Connect(Program.NORTH, archive);

		Player player = new Player(entrance);
		ICommand command = new MapCommand();

		Assert.Equal("MAP", command.Verb);

		Assert.True(
				command.HasValidArguments(
						new[] { "MAP" },
						out string message));

		Assert.Empty(message);

		string output = CaptureOutput(
				() => command.Execute(player, string.Empty));

		Assert.Contains("Dungeon Map", output);
		Assert.Contains("Entrance (YOU ARE HERE)", output);
		Assert.Contains("EAST -> Gallery", output);
		Assert.Contains("NORTH -> Archive", output);
	}

	[Fact]
	public void Execute_DoesNotDisplayDisconnectedRooms()
	{
		Room entrance = new Room("Entrance", "A lit entrance.");
		Room gallery = new Room("Gallery", "A lit gallery.");
		Room isolated = new Room("Isolated", "An isolated room.");

		entrance.Connect(Program.EAST, gallery);

		Player player = new Player(entrance);
		MapCommand command = new MapCommand();

		string output = CaptureOutput(
				() => command.Execute(player, string.Empty));

		Assert.Contains("Entrance", output);
		Assert.Contains("Gallery", output);
		Assert.DoesNotContain("Isolated", output);
	}

	[Fact]
	public void HasValidArguments_RejectsAdditionalArguments()
	{
		MapCommand command = new MapCommand();

		bool valid = command.HasValidArguments(
				new[] { "MAP", "EXTRA" },
				out string message);

		Assert.False(valid);
		Assert.Equal("Use MAP without arguments.", message);
	}

	private static string CaptureOutput(Action action)
	{
		TextWriter originalOutput = Console.Out;

		using StringWriter writer = new StringWriter();

		try
		{
			Console.SetOut(writer);
			action();

			return writer.ToString();
		}
		finally
		{
			Console.SetOut(originalOutput);
		}
	}
}
