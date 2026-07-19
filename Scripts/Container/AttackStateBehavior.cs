using UnityEngine;

namespace Portfolio
{
    public class AttackStateBehavior : StateMachineBehaviour
    {
        public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
        {
            var controller = animator.GetComponent<AttackStateController>();
            if (controller == null)
            {
                Debug.LogWarning($"{nameof(AttackStateController)} not found.");
                return;
            }
            
            controller.EnterAttackState();
        }

        public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
        {
            var controller = animator.GetComponent<AttackStateController>();
            if (controller == null)
            {
                Debug.LogWarning($"{nameof(AttackStateController)} not found.");
                return;
            }
            
            controller.ExitAttackState();
        }
    }
}
