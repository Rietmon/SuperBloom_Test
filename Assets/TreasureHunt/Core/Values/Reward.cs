namespace TreasureHunt.Core
{
    /// <summary>What the player has won: a reward id and an amount. Title and icon live in the Unity layer.</summary>
    public readonly struct Reward
    {
        public string Id { get; }
        public int Amount { get; }

        public Reward(string id, int amount)
        {
            Id = id;
            Amount = amount;
        }
    }
}
