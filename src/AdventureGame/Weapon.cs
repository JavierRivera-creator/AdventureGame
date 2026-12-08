
namespace AdventureGame;

public class Weapon : Item
{
	public Weapon(string name, string description)
					: base(name, description)
	{
	}

	public override bool TryUse(
					Player player,
					string? target,
					out string message)
	{
		ArgumentNullException.ThrowIfNull(player);

		if (!player.Carries(this))
		{
			message = $"You are not carrying the {Name}.";
			return false;
		}

		if (string.IsNullOrWhiteSpace(target))
		{
			message = $"Use the {Name} ON a target.";
			return false;
		}

		Goblin? goblin = player.CurrentRoom.FindGoblin(target);

		if (goblin is null)
		{
			message = $"There is no {target} here.";
			return false;
		}

		if (!player.CurrentRoom.RemoveGoblin(goblin))
		{
			message = $"There is no {target} here.";
			return false;
		}

		message = $"You defeat the {goblin.Name} with the {Name}.";
		return true;
	}
}
