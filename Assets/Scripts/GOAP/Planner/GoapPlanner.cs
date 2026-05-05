using System.Collections.Generic;
using System.Linq;
using UnityEngine;


public class GoapPlanner : IGoapPlanner
{
    public ActionPlan Plan(GoapAgent agent, HashSet<AgentGoal> goals, AgentGoal mostRecentGoal = null)
    {
        // order goals by priority descending
        List<AgentGoal> orderedGoals = goals
            .Where(g => g.DesiredEffects.Any(b => !b.Evaluate()))
            .OrderByDescending(g=> g == mostRecentGoal ? g.Priority - 0.01 : g.Priority)
            .ToList();

        foreach (var goal in orderedGoals) {
            Node goalNode = new Node(null, null, goal.DesiredEffects, 0);

            //if we can find a path to the goal return the plan
            if (FindPath(goalNode, agent.actions)) {
                //if the goalnode has no leaves and no action to perform try a different goal
                if (goalNode.IsLeafDead) continue;

                Stack<AgentAction> actionStack = new Stack<AgentAction>();
                while (goalNode.Leaves.Count > 0) {
                    var cheapestLeaf = goalNode.Leaves.OrderBy(leaf => leaf.Cost).First();
                    goalNode = cheapestLeaf;
                    actionStack.Push(cheapestLeaf.Action);
                }

                return new ActionPlan(goal, actionStack, goalNode.Cost);
            }
        }

        Debug.LogWarning("No Plan Found");
        return null;


    }

    bool FindPath(Node parent, HashSet<AgentAction> actions) {

        var orderedActions = actions.OrderBy(a => a.Cost);

        foreach (var action in orderedActions) {
            var requiredEffects = new HashSet<AgentBelief>(parent.RequiredEffects);

            // remove any effects that evaluate to true, there is no action to take
            requiredEffects.RemoveWhere(b => b.Evaluate());

            // if there are no required effects to fuflil, we have a plan
            if (requiredEffects.Count == 0) {
                return true;
            }

            if (action.Effects.Any(requiredEffects.Contains)) {
                var newRequiredEffects = new HashSet<AgentBelief>(requiredEffects);
                newRequiredEffects.ExceptWith(action.Effects);
                newRequiredEffects.UnionWith(action.Preconditions);

                var newAvailableActions = new HashSet<AgentAction>(actions);
                newAvailableActions.Remove(action);

                var newNode = new Node(parent, action, newRequiredEffects, parent.Cost + action.Cost);

                //explore the node recursively
                if (FindPath(newNode, newAvailableActions)) {
                    parent.Leaves.Add(newNode);
                    newRequiredEffects.ExceptWith(newNode.Action.Preconditions);
                }

                //if all effects at this deph have been satisfied, return true
                if (newRequiredEffects.Count == 0) {
                    return true;
                }

            }


        }
        return false;
    }
}

public class Node { 
    public Node Parent { get; }
    public AgentAction Action { get; }
    public HashSet<AgentBelief> RequiredEffects { get; }
    public List<Node> Leaves { get; }
    public float Cost { get; }

    public bool IsLeafDead => Leaves.Count == 0 && Action == null;

    public Node(Node parent, AgentAction action, HashSet<AgentBelief> requiredEffects, float cost)
    {
        Parent = parent;
        Action = action;
        RequiredEffects = new HashSet<AgentBelief>(requiredEffects);
        Cost = cost;
        Leaves = new List<Node>();  
    }
}
