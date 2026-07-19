using UnityEngine;

namespace Portfolio
{
    public class IdleState : StateBase
    {
        private TargetFinder targetFinder;

        public override void OnInitialize()
        {
            targetFinder = Owner.GetComponent<TargetFinder>();
        }

        public override void OnUpdate(float deltaTime)
        {
            if (targetFinder == null)
                return;

            targetFinder.FindTarget();
        }
    }

    public class MoveState : StateBase
    {
        private IMoveable moveable;
        private TargetFinder targetFinder;

        public override void OnInitialize()
        {
            targetFinder = Owner.GetComponent<TargetFinder>();
            moveable = Owner.GetComponent<IMoveable>();
        }
        
        public override void OnEnter()
        {
            if (moveable == null)
                return;
            
            moveable.StartMove();
        }

        public override void OnUpdate(float deltaTime)
        {
            if(moveable == null)
                return;
            
            var target = targetFinder.FindTarget();
            if (target == null)
                return;
            
            moveable.Movement(target.position);
        }
        
        public override void OnExit()
        {
            if (moveable == null)
                return;
            
            moveable.EndMove();
        }
    }
    
    public class AttackState : StateBase
    {
        private int attackHash;
        private int attackIndexHash;
    
        private Animator animator;
        private AttackStateController attackStateController;

        public override void OnInitialize()
        {
            attackStateController = Owner.GetComponent<AttackStateController>();
            
            attackHash = Animator.StringToHash(Constants.AttackAnimKey);
            attackIndexHash = Animator.StringToHash(Constants.AttackIndexAnimKey);

            animator = Owner.GetComponent<Animator>();
        }

        public override void OnEnter()
        {
            CanExit = false;
            
            animator.SetInteger(attackIndexHash, 0);
            animator.SetTrigger(attackHash);
        }

        public override void OnUpdate(float deltaTime)
        {
            if (attackStateController == null)
                return;
            
            CanExit = !attackStateController.IsInAttackState;
        }

        public override void OnExit()
        {
            // 애니메이션 키이벤트 발동으로 공격 애니메이션 종료 판정 후 idle로 전환
            CanExit = true;
        }
    }
}
