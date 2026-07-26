using System.Reflection.Emit;
using Photon.Pun;
using R3;
using TacticsBoard.InGame.Character;
using TacticsBoard.InGame.MyTurn;
using TacticsBoard.InGame.Team;
using UnityEngine;
using VContainer;

namespace TacticsBoard.InGame.GameSettingManager
{
    public sealed class TurnManager : MonoBehaviourPun
    {
        private ExecuteActionModel _executeActionModel;
        private MyTeamModel _myTeamModel;
        private OpponentTeamModel _opponentTeamModel;
        
        private readonly Subject<Unit> _onChangeTurnSubject = new ();
        public Observable<Unit> OnChangeTurnAsObservable => _onChangeTurnSubject;

        [Inject]
        public void Constructor(IObjectResolver resolver)
        {
            _executeActionModel = resolver.Resolve<ExecuteActionModel>();
            _myTeamModel = resolver.Resolve<MyTeamModel>();
            _opponentTeamModel = resolver.Resolve<OpponentTeamModel>();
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
            print($"isMyAction: {isMyAction}");
            var character = isMyAction ? _myTeamModel.CharacterDict[targetId] : _opponentTeamModel.CharacterDict[targetId];
            _executeActionModel.SetData(new Vector2Int(nextPositionX, nextPositionY), character, isMyAction);
            _onChangeTurnSubject.OnNext(Unit.Default);
        }

        private void OnDestroy()
        {
            _onChangeTurnSubject.Dispose();
        }
    }
}