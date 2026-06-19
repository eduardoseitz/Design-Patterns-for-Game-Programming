using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public sealed class GameEnvironmentManager
{
    private static GameEnvironmentManager Instance;
    
    public List<GameObject> GoalsLocation { get; } = new List<GameObject>();
    public List<GameObject> ObstaclesList { get; } = new List<GameObject>();
    
    public static GameEnvironmentManager Singleton
    {
        get
        {
            if (Instance == null)
            {
                // Singleton initialization.
                Instance = new GameEnvironmentManager();
                Instance.GoalsLocation.AddRange(GameObject.FindGameObjectsWithTag("goal"));
            }

            return Instance;
        }
    }
    
    public void AddObstacle(GameObject obstacle)
    {
        ObstaclesList.Add(obstacle);    
    }

    public void RemoveObstacle(int index)
    {
        ObstaclesList.RemoveAt(index);
    }
}
