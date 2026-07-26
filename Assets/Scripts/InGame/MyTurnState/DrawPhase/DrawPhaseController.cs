using R3;
using TacticsBoard.InGame.Base;

namespace InGame.MyTurn.DrawPhase
{
    /// <summary>
    /// カードを引くだけのフェーズ
    /// 自分が特別化したアイテムであれば、キラエフェクトの演出を入れる
    /// </summary>
    public sealed class DrawPhaseController : InGamePhaseControllerBase
    {
        public override void Initialize(bool isFirstTransition)
        {
            onEndSubject.OnNext(Unit.Default);
        }
    }
}