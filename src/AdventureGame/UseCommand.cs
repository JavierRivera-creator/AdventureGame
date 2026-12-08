
using System;

namespace AdventureGame;

public class UseCommand : ICommand
{
	public string Verb => Program.USE;

	public bool HasValidArguments(string[] words, out string message)
	{
		if (words.Length >= 2 &&
						TryParseArguments(
										string.Join(" ", words, 1, words.Length - 1),
										out _,
										out _))
		{
			message = string.Empty;
			return true;
		}

		message = $"Use {Verb} <object> [ON <target>].";
		return false;
	}

	public static bool TryParseArguments(
					string input,
					out string itemName,
					out string? targetName)
	{
		itemName = string.Empty;
		targetName = null;

		if (string.IsNullOrWhiteSpace(input))
		{
			return false;
		}

		string[] parts = input.Split(
						(char[]?)null,
						StringSplitOptions.RemoveEmptyEntries);

		if (parts.Length == 0)
		{
			return false;
		}

		int onIndex = -1;

		for (int i = 0; i < parts.Length; i++)
		{
			if (string.Equals(
							parts[i],
							"ON",
							StringComparison.OrdinalIgnoreCase))
			{
				if (onIndex >= 0)
				{
					return false;
				}

				onIndex = i;
			}
		}

		if (onIndex < 0)
		{
			itemName = string.Join(" ", parts);
			return true;
		}

		if (onIndex == 0 || onIndex == parts.Length - 1)
		{
			return false;
		}

		itemName = string.Join(" ", parts, 0, onIndex);

		targetName = string.Join(
						" ",
						parts,
						onIndex + 1,
						parts.Length - onIndex - 1);

		return true;
	}

	public void Execute(Player player, string target)
	{
		if (!TryParseArguments(
						target,
						out string itemName,
						out string? targetName))
		{
			Console.WriteLine(
							$"Use {Verb} <object> [ON <target>].");

			return;
		}

		Item? selectedItem = player.FindItem(itemName);

		if (selectedItem is null)
		{
			Console.WriteLine(
							$"You are not carrying {itemName}.");

			return;
		}

		selectedItem.TryUse(
						player,
						targetName,
						out string message);

		Console.WriteLine(message);
	}

	public string DescribeInterruptedAttempt()
	{
		return "You reach for the lamp in the darkness, but something reaches you first.";
	}
}
