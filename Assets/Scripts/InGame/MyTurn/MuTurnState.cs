using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using InGame.MyTurn.DrawPhase;
using R3;
using TacticsBoard.Core;
using TacticsBoard.InGame.Base;
using VContainer;

namespace TacticsBoard.InGame.MyTurn
{
    internal sealed class MuTurnState : IAsyncState, IDisposable
    {
        private readonly List<InGamePhaseControllerBase> _controllerQueue = new();
        
        private int _currentPhaseIndex;
        
        private readonly SerialDisposable _currentPhaseDisposable = new();
        private CompositeDisposable _disposable;

        [Inject]
        public MuTurnState(IObjectResolver resolver)
        {
            _controllerQueue.Add(resolver.Resolve<DrawPhaseController>());
            _controllerQueue.Add(resolver.Resolve<SelectActionPhaseController>());
        }

        UniTask IAsyncState.EnterAsync()
        {
            SetNextPhase(0);
            return UniTask.CompletedTask;
        }

        private void SetNextPhase(int targetIndex, bool isNextPhase = true)
        {
            if (targetIndex >= _controllerQueue.Count)
            {
                // コマンドをすべて終了した場合
            }
            
            _currentPhaseIndex = targetIndex;
            var nextController = _controllerQueue[targetIndex];
            if (isNextPhase)
            {
                nextController.Initialize();
            }
            
            SetSubscribe();

            void SetSubscribe()
            {
                _currentPhaseDisposable.Disposable = nextController.OnEndAsObservable
                    .Subscribe(_ => SetNextPhase(_currentPhaseIndex + 1))
                    .AddTo(_disposable);
                
                _currentPhaseDisposable.Disposable = nextController.OnRedoAsObservable
                    .Subscribe(_ => SetNextPhase(_currentPhaseIndex - 1, false))
                    .AddTo(_disposable);
            }
        }

        UniTask IAsyncState.ExitAsync()
        {
            return UniTask.CompletedTask;
        }

        void IDisposable.Dispose()
        {
            _currentPhaseDisposable.Dispose();
            _disposable?.Dispose();
        }
    }
}
