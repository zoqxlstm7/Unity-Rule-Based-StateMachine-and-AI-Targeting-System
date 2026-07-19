using UnityEngine;

namespace Portfolio
{
    public class AttackStateController : MonoBehaviour
    {
        public bool IsInAttackState { get; private set; }

        public void EnterAttackState()
        {
            IsInAttackState = true;
        }

        public void ExitAttackState()
        {
            IsInAttackState = false;
        }
    }
}