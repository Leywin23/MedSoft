using System.Data;

namespace MedSoftware.DSLs
{
    public class DslProcess<TContext>
    {
        private readonly List<Rule> _rules = new();
        private bool _awaitingThen = false;

        private class Rule
        {
            public Func<TContext, bool> Condition = null!;
            public Action<TContext> Action = null!;
        }

        public static DslProcess<TContext> For() => new();

        public DslProcess<TContext> If(Func<TContext, bool> condition)
        {
            if (_awaitingThen)
                throw new InvalidOperationException("Previous If requires Then");
            _rules.Add(new Rule { Condition = condition });
            _awaitingThen = true;
            return this;
        }

        public DslProcess<TContext> Then(Action<TContext> action)
        {
            if (!_awaitingThen)
                throw new InvalidOperationException("Then must follow If");
            _rules[^1].Action = action;
            _awaitingThen = false;
            return this;
        }

        public void Execute(TContext ctx)
        {
            foreach (var rule in _rules)
            {
                if (rule.Condition(ctx))
                {
                    rule.Action(ctx);
                }
            }
        }




    }
}
