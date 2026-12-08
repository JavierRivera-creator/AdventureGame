
using System;
using static Program;

namespace AdventureGame;

public class Goblin
{
	public string Name { get; }
	public string GuardedDirection { get; }

	public Goblin(string name, string guardedDirection)
	{
		ArgumentNullException.ThrowIfNull(name);
		ArgumentNullException.ThrowIfNull(guardedDirection);

		if (guardedDirection != NORTH &&
										guardedDirection != SOUTH &&
										guardedDirection != EAST &&
										guardedDirection != WEST)
		{
			throw new ArgumentException(
											"A Goblin must guard a cardinal direction.",
											nameof(guardedDirection));
		}

		Name = name;
		GuardedDirection = guardedDirection;
	}

	public bool TryBlockPassage(
									Player player,
									string attemptedDirection,
									out string message)
	{
		return TryBlockPassage(
										player,
										attemptedDirection,
										out message,
										out _);
	}

	public bool TryBlockPassage(
									Player player,
									string attemptedDirection,
									out string message,
									out bool fatalEncounter)
	{
		ArgumentNullException.ThrowIfNull(player);

		fatalEncounter = false;

		if (attemptedDirection != GuardedDirection ||
										!ReferenceEquals(
																		player.CurrentRoom.FindGuard(attemptedDirection),
																		this))
		{
			message = string.Empty;
			return false;
		}

		PlayerHealth resultingHealth = player.ReceiveGoblinAttack();

		if (resultingHealth == PlayerHealth.Wounded)
		{
			message =
											$"The {Name} blocks your path and strikes you. You are Wounded.";
		}
		else
		{
			message =
											$"The {Name} attacks again. You have been defeated.";

			fatalEncounter = true;
		}

		return true;
	}
}
