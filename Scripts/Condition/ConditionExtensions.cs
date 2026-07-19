namespace Portfolio
{
    public static class ConditionExtensions
    {
        public static ICondition And(this ICondition a, ICondition b) => new AndCondition(a, b);
        public static ICondition Or(this ICondition a, ICondition b) => new OrCondition(a, b);
        public static ICondition Not(this ICondition a) => new NotCondition(a);
    }
}
