using UnityEngine;
using UnityEngine.AI;

namespace Portfolio
{
    public class AgentMoveController : MonoBehaviour, IMoveable
    {
        private readonly int moveHash = Animator.StringToHash(Constants.MoveAnimKey);
        
        private NavMeshAgent agent;
        private Animator animator;

        private void Awake()
        {
            agent = GetComponent<NavMeshAgent>();
            animator = GetComponent<Animator>();
            
            if (agent == null)
                return;

            agent.speed = 3.5f;
            agent.stoppingDistance = 2.0f;
            agent.isStopped = false;
            agent.ResetPath();
        }

        #region IMoveable Interface

        public void StartMove()
        {
            if(animator != null)
                animator.SetBool(moveHash, true);
            
            if (agent == null)
                return;
            
            agent.isStopped = false;
            agent.ResetPath();
        }

        public void Movement(Vector3 destination)
        {
            if (agent == null)
                return;
            
            agent.SetDestination(destination);
        }

        public void EndMove()
        {
            if(animator != null)
                animator.SetBool(moveHash, false);
            
            if (agent == null)
                return;

            agent.isStopped = true;
            agent.ResetPath();
        }

        #endregion IMoveable Interface
    }
}
