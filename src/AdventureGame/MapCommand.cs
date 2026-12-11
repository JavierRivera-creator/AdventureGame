
using System;
using System.Collections.Generic;

namespace AdventureGame;

public class MapCommand : ICommand
{
	private static readonly string[] Directions =
	{
				Program.NORTH,
				Program.SOUTH,
				Program.EAST,
				Program.WEST
		};

	public string Verb => "MAP";

	public bool HasValidArguments(string[] words, out string message)
	{
		if (words.Length == 1)
		{
			message = string.Empty;
			return true;
		}

		message = "Use MAP without arguments.";
		return false;
	}

	public void Execute(Player player, string target)
	{
		ArgumentNullException.ThrowIfNull(player);

		Console.WriteLine("Dungeon Map");

		Queue<Room> roomsToVisit = new Queue<Room>();
		HashSet<Room> visited = new HashSet<Room>();

		roomsToVisit.Enqueue(player.CurrentRoom);
		visited.Add(player.CurrentRoom);

		while (roomsToVisit.Count > 0)
		{
			Room room = roomsToVisit.Dequeue();

			string locationMarker =
					ReferenceEquals(room, player.CurrentRoom)
							? " (YOU ARE HERE)"
							: string.Empty;

			Console.WriteLine($"{room.Name}{locationMarker}");

			bool hasConnection = false;

			foreach (string direction in Directions)
			{
				Room? neighbor = room.GetNeighbor(direction);

				if (neighbor is null)
				{
					continue;
				}

				hasConnection = true;

				Door? door = room.GetDoor(direction);

				string doorStatus = door is null
						? string.Empty
						: $" [Door: {GetDoorStatus(door)}]";

				Console.WriteLine(
						$"  {direction} -> {neighbor.Name}{doorStatus}");

				if (visited.Add(neighbor))
				{
					roomsToVisit.Enqueue(neighbor);
				}
			}

			if (!hasConnection)
			{
				Console.WriteLine("  No connected passages.");
			}
		}
	}

	private static string GetDoorStatus(Door door)
	{
		if (door.IsOpen)
		{
			return "open";
		}

		return door.IsLocked ? "locked" : "closed";
	}

	public string DescribeInterruptedAttempt()
	{
		return "You try to study the map, but cannot see in the darkness.";
	}
}
