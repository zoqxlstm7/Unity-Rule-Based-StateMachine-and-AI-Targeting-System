using System;
using UnityEngine;
using UnityEngine.AI;

namespace Portfolio
{
    public class TransitionRule
    {
        public Type ToState { get; }
        private readonly ICondition condition;
 
        public TransitionRule(Type toState, ICondition condition)
        {
            this.ToState = toState;
            this.condition = condition;
        }
 
        public bool CanTransition()
        {
            return condition.Evaluate();
        }
    }

    public class HasTargetCondition : ICondition
    {
        private readonly TargetProvider targetProvider;
        
        public HasTargetCondition(TargetProvider targetProvider)
        {
            this.targetProvider = targetProvider;
        }

        public bool Evaluate()
        {
            if (targetProvider == null)
                return false;
            
            return targetProvider.HasTarget;
        }
    }

    public class AgentHasReachedDestination : ICondition
    {
        private readonly NavMeshAgent agent;

        public AgentHasReachedDestination(NavMeshAgent agent)
        {
            this.agent = agent;
        }
        
        public bool Evaluate()
        {
            if (agent == null || !agent.isOnNavMesh)
                return false;

            if (agent.pathPending)
                return false;

            // 경로가 아예 없으면 "도착"이 아니라 "이동한 적 없음/실패" -> false로 취급
            if (!agent.hasPath)
                return false;

            if (agent.remainingDistance > agent.stoppingDistance)
                return false;

            return agent.velocity.sqrMagnitude <= Single.Epsilon;
        }
    }

    public class TargetInAttackRangeCondition : ICondition
    {
        private readonly TargetProvider targetProvider;
        private readonly AttackInfoProvider attackInfoProvider;

        public TargetInAttackRangeCondition(TargetProvider targetProvider, AttackInfoProvider attackInfoProvider)
        {
            this.targetProvider = targetProvider;
            this.attackInfoProvider = attackInfoProvider;
        }
        
        public bool Evaluate()
        {
            if (targetProvider == null || attackInfoProvider?.trAttacker == null)
                return false;

            if (!targetProvider.HasTarget)
                return false;
        
            var attacker = attackInfoProvider.trAttacker;
            var target = targetProvider.Target;
            var attackRange = attackInfoProvider.attackRange;
            
            var distance = Vector3.Distance(attacker.position, target.position);
            return distance <= attackRange;
        }
    }
}
