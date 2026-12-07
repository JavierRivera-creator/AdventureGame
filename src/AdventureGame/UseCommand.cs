
using System;
using System.Linq;

namespace AdventureGame;

public class UseCommand : ICommand
{
	public string Verb => Program.USE;

	public bool HasValidArguments(string[] words, out string message)
	{
		if (words.Length >= 2)
		{
			message = string.Empty;
			return true;
		}

		message = $"Use {Verb} followed by an item name.";
		return false;
	}

	public void Execute(Player player, string target)
	{
		Item? item = player.Inventory.FirstOrDefault(
				current => string.Equals(
						current.Name,
						target,
						StringComparison.OrdinalIgnoreCase));

		if (item is null)
		{
			Console.WriteLine($"You are not carrying {target}.");
			return;
		}

		if (item is not Lamp lamp)
		{
			Console.WriteLine($"You cannot use the {item.Name}.");
			return;
		}

		Console.WriteLine(lamp.Toggle(player.CurrentRoom));
	}

	public string DescribeInterruptedAttempt()
	{
		return "You reach for the lamp in the darkness, but something reaches you first.";
	}
}
