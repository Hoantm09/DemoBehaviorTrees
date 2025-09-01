using System.Collections.Generic;

public class Sequence : BTNode
{
    private List<BTNode> children;

    public Sequence(List<BTNode> nodes)
    {
        children = nodes;
    }

    public override State Evaluate()
    {
        bool running = false;

        foreach (var node in children)
        {
            var result = node.Evaluate();
            if (result == State.Failure) return State.Failure;
            if (result == State.Running) running = true;
        }
        return running ? State.Running : State.Success;
    }
}
