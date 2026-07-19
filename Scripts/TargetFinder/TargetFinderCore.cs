using System;
using UnityEngine;

namespace Portfolio
{
    [Serializable]
    public class AttackInfoProvider
    {
        public Transform trAttacker;
        
        public float attackRange;
        public LayerMask targetMask;
    }
    
    public class TargetProvider
    {
        public Transform Target;
        public bool HasTarget => Target != null;
    }
    
    public interface ITargetFinder
    {
        TargetProvider TargetProvider { get; }
        Transform FindTarget();
    }
    
    [Serializable]
    public abstract class TargetFinderBase : ITargetFinder
    {
        protected Transform TrOwner;
        protected LayerMask TargetMask;

        public TargetProvider TargetProvider { get; protected set; } = new ();

        protected TargetFinderBase(Transform trOwner, LayerMask targetMask)
        {
            this.TrOwner = trOwner;
            this.TargetMask = targetMask;
        }

        #region ITargetFinder Interface

        public abstract Transform FindTarget();

        #endregion ITargetFinder Interface
    }
}
