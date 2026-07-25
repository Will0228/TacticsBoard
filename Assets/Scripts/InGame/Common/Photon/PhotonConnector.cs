using Photon.Pun;
using Photon.Realtime;
using R3;

namespace TacticsBoard.InGame.Common
{
    public sealed class PhotonConnector : MonoBehaviourPunCallbacks
    {
        private readonly Subject<Unit> _onJoinedRoomSubject = new ();
        public Observable<Unit> OnJoinedRoomAsObservable => _onJoinedRoomSubject;
        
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
            print("ロビーに参加しました。部屋への参加または作成を試みます。");
            
            // 既存の部屋があれば参加し、なければ新しく部屋を作る
            PhotonNetwork.JoinRandomOrCreateRoom();
        }

        // 部屋の作成に成功したとき（先発プレイヤー側で呼ばれる）
        public override void OnCreatedRoom()
        {
            print("【部屋を作成しました】");
        }

        // 部屋への参加（または作成完了）が完了したときに呼ばれる
        public override void OnJoinedRoom()
        {
            print($"【部屋に参加しました】現在のルーム名: {PhotonNetwork.CurrentRoom.Name}, IsMasterClient: {PhotonNetwork.IsMasterClient}");
            
            // 確実に部屋に入ったタイミングで通知を送る
            _onJoinedRoomSubject.OnNext(Unit.Default);
        }

        private void OnDestroy()
        {
            _onJoinedRoomSubject.Dispose();
        }
    }
}