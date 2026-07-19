using System;
using System.Collections.Generic;
using UnityEngine;

namespace Portfolio
{
    public interface IStateMachine
    {
        float ElapsedTime { get; }
        
        void AddState(IState state);
        void UpdateMachine(float deltaTime);
    }
    
    public abstract class StateMachineBase : IStateMachine
    {
        protected IState CurrentState;
        private IState previousState;
        
        public float ElapsedTime { get; private set; }
        
        protected readonly Dictionary<Type, IState> DictStates = new();

        protected readonly GameObject Owner;
        
        protected StateMachineBase(GameObject owner, IState initialState)
        {
            this.Owner = owner;

            AddState(initialState);
            
            CurrentState = initialState;
            initialState.OnEnter();
        }
        
        public void AddState(IState state)
        {
            state.SetOwnerAndStateMachine(Owner, this);
            state.OnInitialize();
            
            DictStates.TryAdd(state.GetType(), state);
        }

        public virtual void UpdateMachine(float deltaTime)
        {
            ElapsedTime += deltaTime;

            if (CurrentState == null)
                return;
            
            CurrentState.OnUpdate(deltaTime);
        }

        protected void ChangeState(Type changeType)
        {
            if (!DictStates.TryGetValue(changeType, out var changeState))
                return;
        
            ElapsedTime = 0.0f;
            CurrentState.OnExit();
            
            previousState = CurrentState;
            CurrentState = changeState;
            
            CurrentState.OnEnter();
        }
    }

    public class RuleBasedStateMachine : StateMachineBase
    {
        // 모든 상태 공통 (사망, 상태 이상 등)
        private readonly List<TransitionRule> globalRules = new();
        private readonly Dictionary<Type, List<TransitionRule>> dictRules = new();
        
        public RuleBasedStateMachine(GameObject owner, IState initialState) : base(owner, initialState) {}
        
        public void AddGlobalRule(Type toState, ICondition condition)
        {
            globalRules.Add(new TransitionRule(toState, condition));
        }

        public void AddRules(Type fromState, Type toState, ICondition condition)
        {
            AddRule(fromState, toState, condition);
        }
        
        private void AddRule(Type fromState, Type toState, ICondition condition)
        {
            if (fromState == toState)
            {
                throw new InvalidOperationException($"자기 자신으로의 전이 규칙은 허용하지 않습니다: {fromState.Name} -> {toState.Name}");
            }

            if (!dictRules.TryGetValue(fromState, out var rules))
            {
                rules = new();
                dictRules.TryAdd(fromState, rules);
            }

            rules.Add(new TransitionRule(toState, condition));
        }

        private bool CanTransition(TransitionRule rule)
        {
            var fromType = CurrentState.GetType();
            
            if(fromType == rule.ToState)
                return false;
            if(!rule.CanTransition())
                return false;

            return true;
        }

        public override void UpdateMachine(float deltaTime)
        {
            base.UpdateMachine(deltaTime);
            
            if (!CurrentState.CanExit)
                return;
            
            foreach (var globalRule in globalRules)
            {
                if (!CanTransition(globalRule))
                    continue;
                
                RequestChangeState(globalRule.ToState);
                return;
            }
            
            if(!dictRules.TryGetValue(CurrentState.GetType(), out var rules))
                return;

            foreach (var rule in rules)
            {
                if(!CanTransition(rule))
                    continue;
                
                RequestChangeState(rule.ToState);
                break;
            }
        }

        private void RequestChangeState(Type toState)
        {
            var fromType = CurrentState.GetType();
            
            Debug.Log($"current: {fromType.Name}, next: {toState.Name}");
            ChangeState(toState);
        }
    }

    public class ManualStateMachine : StateMachineBase
    {
        public ManualStateMachine(GameObject owner, IState initialState) : base(owner, initialState) {}
        
        public void RequestChangeState(Type changeType)
        {
            ChangeState(changeType);
        }
    }
}
