
namespace AdventureGame;

public class Lamp : Item
{
	public bool IsOn { get; private set; }

	public Lamp(string name, string description) : base(name, description)
	{
	}

	public string Toggle(Player player)
	{
		ArgumentNullException.ThrowIfNull(player);

		IsOn = !IsOn;

		if (IsOn)
		{
			return "The Lamp is now on.";
		}

		return player.CurrentRoom.IsLit
						? "The Lamp is now off."
						: "The Lamp is now off." +
							System.Environment.NewLine +
							"The room falls dark.";
	}

	public override bool TryUse(
					Player player,
					string? target,
					out string message)
	{
		ArgumentNullException.ThrowIfNull(player);

		if (!string.IsNullOrWhiteSpace(target))
		{
			message = "The Lamp does not require a target.";
			return false;
		}

		message = Toggle(player);
		return true;
	}
}
