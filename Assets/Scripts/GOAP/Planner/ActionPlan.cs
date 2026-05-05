using System.Collections.Generic;
using UnityEngine;

public class ActionPlan
{
    public AgentGoal AgentGoal { get; }
    public Stack<AgentAction> Actions { get; }
    public float TotalCost { get; set; }

    public ActionPlan(AgentGoal agentGoal, Stack<AgentAction> actions, float totalCost)
    {
        AgentGoal = agentGoal;
        Actions = actions;
        TotalCost = totalCost;
    }
}
