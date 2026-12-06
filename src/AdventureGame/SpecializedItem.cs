namespace AdventureGame;

public abstract class SpecializedItem : Item
{
    protected SpecializedItem(string name, string description) : base(name, description)
    {
    }

    public abstract override bool TryUse(Player player, string? target, out string message);
}
