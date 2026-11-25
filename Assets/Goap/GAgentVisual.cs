using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[ExecuteAlways]
public class GAgentVisual : MonoBehaviour
{
    public Gagent thisAgent;

    public string agentName;
    public string currentAction;

    [TextArea]
    public string actions;

    [TextArea]
    public string goals;

    void OnEnable()
    {
        thisAgent = GetComponent<Gagent>();
    }

    void Update()
    {
        if (thisAgent == null)
            return;

        agentName = thisAgent.gameObject.name;

        currentAction = thisAgent.currentAction != null
            ? thisAgent.currentAction.actionName
            : "None";

        actions = "";

        foreach (GAction a in thisAgent.actions)
        {
            actions += a.actionName + "\n";
        }

        goals = "";

        foreach (KeyValuePair<SubGoal, int> g in thisAgent.goals)
        {
            foreach (KeyValuePair<string, int> s in g.Key.sgoals)
            {
                goals += s.Key + ": " + s.Value +
                    " | Priority: " + g.Value + "\n";
            }
        }
    }
}