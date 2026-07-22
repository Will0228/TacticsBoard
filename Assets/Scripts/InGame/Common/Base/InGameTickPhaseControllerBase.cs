using TacticsBoard.InGame.Base;

namespace TacticsBoard.InGame.Common
{
    public abstract class InGameTickPhaseControllerBase : InGamePhaseControllerBase
    {
        public abstract void ManualUpdate(float deltaTime);
    }
}