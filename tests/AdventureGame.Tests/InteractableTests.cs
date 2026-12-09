
using AdventureGame;
using Xunit;

namespace AdventureGame.Tests;

public class InteractableTests
{
    [Fact]
    public void PlaceInteractable_StoresAndFindsObjectThroughInterface()
    {
        Room room = new Room("Storage", "A small storeroom.");

        FakeInteractable interactable =
                        new FakeInteractable("Lever");

        room.PlaceInteractable(interactable);

        IInteractable? found =
                        room.FindInteractable("lever");

        Assert.NotNull(found);
        Assert.Same(interactable, found);
        Assert.Contains(interactable, room.Interactables);
    }

    [Fact]
    public void InteractThroughInterface_UsesContractAndReturnsMessage()
    {
        FakeInteractable interactable =
                        new FakeInteractable("Test Mechanism");

        IInteractable contract = interactable;

        bool result = contract.TryInteract(out string message);

        Assert.True(result);
        Assert.Equal("The mechanism was activated.", message);
        Assert.Equal("activated", contract.Status);
    }

    private sealed class FakeInteractable : IInteractable
    {
        public string Name { get; }

        public string Status { get; private set; } = "inactive";

        public FakeInteractable(string name)
        {
            Name = name;
        }

        public bool TryInteract(out string message)
        {
            Status = "activated";
            message = "The mechanism was activated.";
            return true;
        }
    }
}
