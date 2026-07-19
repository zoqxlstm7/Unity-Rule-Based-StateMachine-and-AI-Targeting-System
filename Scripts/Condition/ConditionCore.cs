using System;

namespace Portfolio
{
    public interface ICondition
    {
        bool Evaluate();
    }
    
    public sealed class AndCondition : ICondition
    {
        private readonly ICondition[] conditions;
 
        public AndCondition(params ICondition[] conditions)
        {
            this.conditions = conditions;
        }
        
        public bool Evaluate()
        {
            foreach (var condition in conditions)
            {
                if (!condition.Evaluate())
                    return false;
            }
            
            return true;
        }
    }
 
    public sealed class OrCondition : ICondition
    {
        private readonly ICondition[] conditions;
 
        public OrCondition(params ICondition[] conditions)
        {
            this.conditions = conditions;
        }
 
        public bool Evaluate()
        {
            foreach (var condition in conditions)
            {
                if (condition.Evaluate())
                    return true;
            }

            return false;
        }
    }
 
    public sealed class NotCondition : ICondition
    {
        private readonly ICondition condition;
 
        public NotCondition(ICondition condition)
        {
            this.condition = condition;
        }
 
        public bool Evaluate() => !condition.Evaluate();
    }
    
    public sealed class FuncCondition : ICondition
    {
        private readonly Func<bool> predicate;
 
        public FuncCondition(Func<bool> predicate)
        {
            this.predicate = predicate;
        }
 
        public bool Evaluate() => predicate();
    }
}
