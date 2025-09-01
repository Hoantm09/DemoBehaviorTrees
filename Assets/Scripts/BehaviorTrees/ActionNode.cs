using System;

public class ActionNode : BTNode
{
    private Func<State> action;
    public ActionNode(Func<State> action) { this.action = action; }

    public override State Evaluate() => action();
}
