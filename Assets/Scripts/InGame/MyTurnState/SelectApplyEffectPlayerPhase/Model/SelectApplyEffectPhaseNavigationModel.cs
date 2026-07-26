namespace TacticsBoard.InGame.MyTurn
{
    public sealed class SelectApplyEffectPhaseNavigationModel
    {
        public int CurrentSelectedCharacterIndex { get; private set; } = 0;

        public void ChangeSelectedCharacterIndex(int index) => CurrentSelectedCharacterIndex = index;
    }
}