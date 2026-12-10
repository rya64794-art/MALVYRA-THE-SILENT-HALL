
using UnityEngine;
using System.Collections.Generic;

public class MultiplayerTeamObjective : MonoBehaviour
{
    [System.Serializable]
    public class Objective
    {
        public string objectiveName;
        public bool completed;
    }

    public List<Objective> objectives =
        new List<Objective>();

    public void AddObjective(string objectiveName)
    {
        if (string.IsNullOrWhiteSpace(objectiveName))
            return;

        objectives.Add(new Objective
        {
            objectiveName = objectiveName,
            completed = false
        });
    }

    public void CompleteObjective(int index)
    {
        if (index < 0 || index >= objectives.Count)
            return;

        objectives[index].completed = true;

        Debug.Log(
            "Objective completed: " +
            objectives[index].objectiveName
        );
    }

    public int GetCompletedObjectives()
    {
        int count = 0;

        foreach (Objective objective in objectives)
        {
            if (objective.completed)
                count++;
        }

        return count;
    }

    public bool AllObjectivesCompleted()
    {
        if (objectives.Count == 0)
            return false;

        return GetCompletedObjectives() ==
               objectives.Count;
    }
}
