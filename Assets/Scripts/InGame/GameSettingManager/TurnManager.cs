using System.Reflection.Emit;
using Photon.Pun;
using R3;
using TacticsBoard.InGame.Character;
using TacticsBoard.InGame.MyTurn;
using TacticsBoard.InGame.Team;
using TacticsBoard.InGame.Utility;
using UnityEngine;
using VContainer;

namespace TacticsBoard.InGame.GameSettingManager
{
    public sealed class TurnManager : MonoBehaviourPun
    {
        private ExecuteActionModel _executeActionModel;
        private MyTeamModel _myTeamModel;
        private OpponentTeamModel _opponentTeamModel;
        private OnlinePositionAdjustUtility _onlinePositionAdjustUtility;
        
        private readonly Subject<Unit> _onChangeTurnSubject = new ();
        public Observable<Unit> OnChangeTurnAsObservable => _onChangeTurnSubject;

        [Inject]
        public void Constructor(IObjectResolver resolver)
        {
            _executeActionModel = resolver.Resolve<ExecuteActionModel>();
            _myTeamModel = resolver.Resolve<MyTeamModel>();
            _opponentTeamModel = resolver.Resolve<OpponentTeamModel>();
            _onlinePositionAdjustUtility = resolver.Resolve<OnlinePositionAdjustUtility>();
        }
        
        public void NotifyTurnResult(Vector2Int nextPosition, CharacterPresenter target)
        {
            var actorNumber = PhotonNetwork.LocalPlayer.ActorNumber;
            photonView.RPC(nameof(RpcOnTurnResultCompleted), RpcTarget.All, nextPosition.x, nextPosition.y, target.Id, actorNumber);
        }
        
        [PunRPC]
        private void RpcOnTurnResultCompleted(int nextPositionX, int nextPositionY, string targetId, int actorNumber)
        {
            var isMyAction = PhotonNetwork.LocalPlayer.ActorNumber == actorNumber;
            var character = isMyAction ? _myTeamModel.CharacterDict[targetId] : _opponentTeamModel.CharacterDict[targetId];
            var nextPosition = isMyAction
                ? new Vector2Int(nextPositionX, nextPositionY)
                : _onlinePositionAdjustUtility.GetReversePosition(new Vector2Int(nextPositionX, nextPositionY));
            _executeActionModel.SetData(nextPosition, character, isMyAction);
            _onChangeTurnSubject.OnNext(Unit.Default);
        }

        private void OnDestroy()
        {
            _onChangeTurnSubject.Dispose();
        }
    }
}