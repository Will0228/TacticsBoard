namespace TacticsBoard.InGame.Base
{
    public sealed record CardData
    {
        public ulong Id { get; init; }
        public byte Cost { get; init; }
    }
}