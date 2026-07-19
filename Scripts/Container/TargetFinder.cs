using UnityEngine;

namespace Portfolio
{
    public class TargetFinder : MonoBehaviour
    {
        [SerializeField] private AttackInfoProvider attackInfoProvider = new ();
        public AttackInfoProvider AttackInfoProvider => attackInfoProvider;
        
        private ITargetFinder targetFinder;
        public TargetProvider TargetProvider => targetFinder.TargetProvider;

#if UNITY_EDITOR
        private void OnValidate()
        {
            attackInfoProvider.trAttacker = transform;
        }
#endif

        private void Awake()
        {
            targetFinder = new NearestTargetFinder(transform, attackInfoProvider.targetMask);
        }

        public void ChangeTargetFinder(ITargetFinder targetFinder)
        {
            this.targetFinder = targetFinder;
        }

        public Transform FindTarget()
        {
            if (targetFinder == null)
                return null;
            
            return targetFinder.FindTarget();
        }
    }
}
