using Cysharp.Threading.Tasks;
using UnityEngine;
using VContainer;

namespace TacticsBoard.InGame.Common
{
    public sealed class StartPlayerTurnDirectionPresenter
    {
        private StartPlayerTurnDirectionView _view;

        public void Inject(StartPlayerTurnDirectionView view)
        {
            _view = view;
        }

        public async UniTask FireActionAsync(string text) => await _view.FireActionAsync(text);
        
        public void ManualDestroy() => _view.ManualDestroy();
    }
}