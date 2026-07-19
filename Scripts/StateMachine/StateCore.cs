using UnityEngine;

namespace Portfolio
{
    public interface IState
    {
        // 전이된 state 유지 검사
        bool CanExit { get; }

        void SetOwnerAndStateMachine(GameObject owner, IStateMachine stateMachine);
        
        void OnInitialize();
        void OnEnter();
        void OnUpdate(float deltaTime);
        void OnExit();
    }
    
    public abstract class StateBase : IState
    {
        protected GameObject Owner;
        private IStateMachine stateMachine;

        public bool CanExit { get; protected set; } = true;
        public float ElapsedTime => stateMachine.ElapsedTime;

        public void SetOwnerAndStateMachine(GameObject owner, IStateMachine stateMachine)
        {
            this.Owner = owner;
            this.stateMachine = stateMachine;
        }
        
        public virtual void OnInitialize() {}
        public virtual void OnEnter() {}
        public abstract void OnUpdate(float deltaTime);
        public virtual void OnExit() {}
    }
}
