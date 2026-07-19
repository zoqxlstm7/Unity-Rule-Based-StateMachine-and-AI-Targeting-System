using UnityEngine;
using UnityEngine.AI;

namespace Portfolio
{
    public class Actor : MonoBehaviour
    {
        private IStateMachine stateMachine;

        private void Start()
        {
            InitializeStateMachine();
        }

        private void Update()
        {
            stateMachine.UpdateMachine(Time.deltaTime);
        }

        private void InitializeStateMachine()
        {
            var ruleBasedStateMachine = new RuleBasedStateMachine(gameObject, new IdleState());
            ruleBasedStateMachine.AddState(new MoveState());
            ruleBasedStateMachine.AddState(new AttackState());
            
            var agent = GetComponent<NavMeshAgent>();
            var targetFinder = GetComponent<TargetFinder>();
                    
            var targetProvider = targetFinder.TargetProvider;
            var attackInfoProvider = targetFinder.AttackInfoProvider;

            var attackStateController = GetComponent<AttackStateController>();
            
            var hasTarget = new HasTargetCondition(targetProvider);
            var inAttackRange = new TargetInAttackRangeCondition(targetProvider, attackInfoProvider);
            var agentReachedDestination = new AgentHasReachedDestination(agent);
            
            ruleBasedStateMachine.AddGlobalRule(typeof(MoveState), hasTarget.And(inAttackRange.Not()));
            ruleBasedStateMachine.AddGlobalRule(typeof(AttackState), inAttackRange);

            ruleBasedStateMachine.AddRules(typeof(MoveState), typeof(IdleState), agentReachedDestination.Or(hasTarget.Not()));
            ruleBasedStateMachine.AddRules(typeof(AttackState), typeof(IdleState), new FuncCondition(() => !attackStateController.IsInAttackState));
            
            stateMachine = ruleBasedStateMachine;
        }
    }
}
