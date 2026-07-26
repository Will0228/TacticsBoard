using Photon.Pun;
using Photon.Realtime;
using R3;

namespace TacticsBoard.InGame.Common
{
    public sealed class PhotonConnector : MonoBehaviourPunCallbacks
    {
        private readonly Subject<Unit> _onGameStartReadySubject = new ();
        public Observable<Unit> OnGameStartReadyAsObservable => _onGameStartReadySubject;
        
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
            print("ロビーに参加しました。既存の部屋への参加を試みます。");
            
            // まずは既存の部屋（誰かが作った部屋）への参加を試みる
            PhotonNetwork.JoinRandomRoom();
        }

        // 既存の部屋がなくて「JoinRandomRoom」に失敗した時に呼ばれるコールバック
        public override void OnJoinRandomFailed(short returnCode, string message)
        {
            print("既存の部屋が見つからなかったため、新しく部屋を作成します。");
            
            // 部屋がない＝1人目のプレイヤーなので、自分で部屋を作る（ここで OnCreatedRoom が呼ばれる）
            // ルーム名やオプション（最大人数2人など）を指定して作成
            RoomOptions roomOptions = new RoomOptions { MaxPlayers = 2 };
            PhotonNetwork.CreateRoom(null, roomOptions);
        }

        // 1人目のプレイヤーが部屋の作成に成功したとき
        public override void OnCreatedRoom()
        {
            print("【部屋を作成しました（MasterClient）】");
        }

        // 部屋の作成、または既存の部屋への参加が「成功したとき」に共通で呼ばれる
        public override void OnJoinedRoom()
        {
            print($"【部屋に参加しました】現在のルーム名: {PhotonNetwork.CurrentRoom.Name}, IsMasterClient: {PhotonNetwork.IsMasterClient}");
            CheckGameStartCondition();
        }
        
        // 【新しく誰かが部屋に入ってきたとき】に呼ばれるコールバック
        public override void OnPlayerEnteredRoom(Player newPlayer)
        {
            print($"新しいプレイヤーが入室しました。現在の人数: {PhotonNetwork.CurrentRoom.PlayerCount}");

            // 1人目の部屋に、2人目のプレイヤーが入ってきたときにこれが呼ばれる
            CheckGameStartCondition();
        }
        
        /// <summary>
        /// 両者が揃ったかチェックし、揃っていればゲーム開始する
        /// </summary>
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