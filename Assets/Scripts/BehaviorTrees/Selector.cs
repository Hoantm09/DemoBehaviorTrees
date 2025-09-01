using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Selector : BTNode
{
    private List<BTNode> children;

    public Selector(List<BTNode> nodes)
    {
        children = nodes;
    }

    public override State Evaluate()
    {
        foreach (var node in children)
        {
            switch (node.Evaluate())
            {
                case State.Success:
                    return State.Success;
                case State.Running:
                    return State.Running;
            }
        }
        return State.Failure;
    }
}
