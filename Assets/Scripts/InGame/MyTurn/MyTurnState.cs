using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using InGame.MyTurn.DrawPhase;
using R3;
using TacticsBoard.Core;
using TacticsBoard.InGame.Base;
using TacticsBoard.InGame.Common;
using UnityEngine;
using VContainer;

namespace TacticsBoard.InGame.MyTurn
{
    public sealed class MyTurnState : TickableStateBase
    {
        private readonly List<InGamePhaseControllerBase> _controllerQueue = new();
        
        private int _currentPhaseIndex;
        
        private CompositeDisposable _phaseDisposable = new();

        [Inject]
        public MyTurnState(IObjectResolver resolver) : base(resolver)
        {
            _controllerQueue.Add(resolver.Resolve<DrawPhaseController>());
            _controllerQueue.Add(resolver.Resolve<SelectActionPhaseController>());
            _controllerQueue.Add(resolver.Resolve<SelectApplyEffectPhaseController>());
            _controllerQueue.Add(resolver.Resolve<ExecuteActionPhaseController>());
        }

        protected override UniTask ExitAsync()
        {
            return UniTask.CompletedTask;
        }

        protected override void ManualUpdate(float deltaTime)
        {
            if (_controllerQueue[_currentPhaseIndex] is InGameTickPhaseControllerBase tickController)
            {
                tickController.ManualUpdate(deltaTime);
            }
        }

        protected override UniTask EnterAsync()
        {
            Debug.LogWarning("あなたのターンです");
            SetNextPhase(0);
            return UniTask.CompletedTask;
        }

        private void SetNextPhase(int targetIndex, bool isNextPhase = true)
        {
            _phaseDisposable?.Clear();
            _phaseDisposable?.Dispose();
            _phaseDisposable = new CompositeDisposable();
            
            // コマンドをすべて終了した場合
            if (targetIndex >= _controllerQueue.Count)
            {
                foreach (var controller in _controllerQueue)
                {
                    ((IDisposable)controller).Dispose();
                }
            }
            
            _currentPhaseIndex = targetIndex;
            var nextController = _controllerQueue[targetIndex];
            SetSubscribe();

            nextController.Initialize(isNextPhase);
            return;
            
            void SetSubscribe()
            {
                nextController.OnEndAsObservable
                    .Subscribe(_ => SetNextPhase(_currentPhaseIndex + 1))
                    .AddTo(_phaseDisposable);
                
                nextController.OnRedoAsObservable
                    .Subscribe(_ => SetNextPhase(_currentPhaseIndex - 1, false))
                    .AddTo(_phaseDisposable);
            }
        }

        public override void Dispose()
        {
            base.Dispose();
            _phaseDisposable?.Clear();
            _phaseDisposable?.Dispose();
        }
    }
}
