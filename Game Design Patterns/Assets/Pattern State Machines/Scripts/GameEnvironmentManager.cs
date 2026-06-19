using System.Collections.Generic;
using UnityEngine;
using System.Linq;

namespace PatternStateMachines
{
     // Singleton class.

    public sealed class GameEnvironmentManager
    {
        #region Declarations

        // Singleton pattern.
        private static GameEnvironmentManager instance;

        private List<GameObject> checkpoints = new();
        private GameObject safe;

        #endregion
        
        #region Getters and Setters

        public List<GameObject> Checkpoints => checkpoints;

        public GameObject Safe => safe;

        #endregion

        #region Helper Methods

        /// <summary>
        /// Singleton constructor method.
        /// </summary>
        public static GameEnvironmentManager Singleton
        {
            get
            {
                if (instance == null)
                {
                    instance = new GameEnvironmentManager();

                    // Get checkpoints.
                    instance.checkpoints.AddRange(GameObject.FindGameObjectsWithTag("Checkpoint"));

                    // Reorder checkpoints in ascending alphabetic order.
                    instance.checkpoints = instance.checkpoints.OrderBy(waypoint => waypoint.name).ToList();

                    // Get safe location.
                    instance.safe = GameObject.FindGameObjectWithTag("Safe");
                }

                return instance;
            }
        }

        #endregion
        
    }
}
