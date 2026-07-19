using UnityEngine;

namespace Portfolio
{
    public class NearestTargetFinder : TargetFinderBase
    {
        private readonly Collider[] targets = new Collider[50];
        
        public NearestTargetFinder(Transform trOwner, LayerMask targetMask) : base(trOwner, targetMask) {}

        public override Transform FindTarget()
        {
            float minDistance = Mathf.Infinity;
            int targetIndex = 0;
        
            var count = Physics.OverlapSphereNonAlloc(TrOwner.position, 100.0f, targets, TargetMask);
            for (int i = 0; i < count; i++)
            {
                var targetPos =  targets[i].transform.position;
                var distance = Vector3.Distance(TrOwner.position, targetPos);
            
                if (distance < minDistance)
                {
                    minDistance = distance;
                    targetIndex = i;
                }
            }
        
            var target = count != 0 ? targets[targetIndex].transform : null;
            TargetProvider.Target = target;
            
            return target;
        }
    }
}
