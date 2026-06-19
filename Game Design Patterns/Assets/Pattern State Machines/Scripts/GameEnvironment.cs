using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public sealed class GameEnvironment
{
    private static GameEnvironment instance;
    
    private List<GameObject> checkpoints = new();

    public List<GameObject> Checkpoints => checkpoints;

    public static GameEnvironment Singleton
    {
        get
        {
            if (instance == null)
            {
                instance = new GameEnvironment();
                
                // Get checkpoints.
                instance.checkpoints.AddRange(GameObject.FindGameObjectsWithTag("Checkpoint"));

                // Reorder checkpoints in ascending alphabetic order.
                instance.checkpoints = instance.checkpoints.OrderBy(waypoint => waypoint.name).ToList();
            }
            return instance;
        }
    }
}
