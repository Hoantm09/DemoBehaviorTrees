using System;

public class ConditionNode : BTNode
{
    private Func<bool> condition;
    public ConditionNode(Func<bool> condition) { this.condition = condition; }

    public override State Evaluate() => condition() ? State.Success : State.Failure;
}
