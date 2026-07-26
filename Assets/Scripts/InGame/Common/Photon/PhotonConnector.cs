using Photon.Pun;
using Photon.Realtime;
using R3;
using UnityEngine;
using VContainer;

namespace TacticsBoard.InGame.Common
{
    public sealed class PhotonConnector : MonoBehaviourPunCallbacks
    {
        private InGameCommonModel _commonModel;
        
        private readonly Subject<Unit> _onGameStartReadySubject = new ();
        public Observable<Unit> OnGameStartReadyAsObservable => _onGameStartReadySubject;

        [Inject]
        public void Constructor(IObjectResolver resolver)
        {
            _commonModel = resolver.Resolve<InGameCommonModel>();
        }
        
        private void Start()
        {
            print("Photonへの接続を開始します...");
            PhotonNetwork.ConnectUsingSettings();
        }

        public override void OnConnectedToMaster()
        {
            print("Photonのマスターサーバーに正常に接続しました！");
            PhotonNetwork.JoinLobby();
        }

        public override void OnJoinedLobby()
        {
            print("ロビーに参加しました。マッチング（部屋の参加または作成）を試みます。");
            
            // 【重要】JoinRandom と Create を別々にせず、これ一つで安全に処理する
            // 誰かが待っていればそこに参加し、誰もいなければ自動で自分が作成者になる
            RoomOptions roomOptions = new RoomOptions 
            { 
                MaxPlayers = 2,
                IsOpen = true,
                IsVisible = true
            };
            
            PhotonNetwork.JoinRandomOrCreateRoom(null, 2, MatchmakingMode.FillRoom, TypedLobby.Default, null,  roomOptions: roomOptions);
        }

        // 部屋の作成、または既存の部屋への参加が「成功したとき」に必ず呼ばれる
        public override void OnJoinedRoom()
        {
            print($"【部屋に参加しました】現在の人数: {PhotonNetwork.CurrentRoom.PlayerCount}/{PhotonNetwork.CurrentRoom.MaxPlayers}");
            
            CheckGameStartCondition();
        }

        // 部屋の作成自体に失敗したとき（極稀に起きた場合の保険）
        public override void OnCreateRoomFailed(short returnCode, string message)
        {
            print($"部屋の作成に失敗しました: {message}。再度マッチングを試みます。");
            // 必要に応じて再トライ処理などをここに記述
        }

        public override void OnPlayerEnteredRoom(Player newPlayer)
        {
            print($"新しいプレイヤーが入室しました。現在の人数: {PhotonNetwork.CurrentRoom.PlayerCount}");
            CheckGameStartCondition();
        }

        private void CheckGameStartCondition()
        {
            if (PhotonNetwork.CurrentRoom.PlayerCount == 2)
            {
                print("【両者の接続を確認】ゲームを開始します！");
                _onGameStartReadySubject.OnNext(Unit.Default);
            }
        }

        private void OnDestroy()
        {
            _onGameStartReadySubject.Dispose();
        }
    }
}