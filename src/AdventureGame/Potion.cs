
namespace AdventureGame;

public class Potion : Item
{
	public Potion(string name, string description)
					: base(name, description)
	{
	}

	public override bool TryUse(
					Player player,
					string? target,
					out string message)
	{
		ArgumentNullException.ThrowIfNull(player);

		if (!string.IsNullOrWhiteSpace(target))
		{
			message = "The Potion does not require a target.";
			return false;
		}

		return player.TryRecoverWithPotion(this, out message);
	}
}
