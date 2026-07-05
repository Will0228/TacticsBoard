using System;
using R3;

namespace TacticsBoard.InGame.Base
{
    public abstract class InGamePhaseControllerBase : IDisposable
    {
        protected CompositeDisposable disposable;
        
        protected Subject<Unit> onRedoSubject = new();
        public Observable<Unit> OnRedoAsObservable => onRedoSubject;
        
        protected Subject<Unit> onEndSubject = new();
        public Observable<Unit> OnEndAsObservable => onEndSubject;
        
        public abstract void Initialize();
        
        void IDisposable.Dispose()
        {
            disposable.Dispose();
            onRedoSubject.Dispose();
            onEndSubject.Dispose();
        }
    }
}
