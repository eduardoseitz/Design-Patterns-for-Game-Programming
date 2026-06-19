using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class AIControl : MonoBehaviour {
	
	UnityEngine.AI.NavMeshAgent agent;
    Animator anim;
    Vector3 lastGoal;


	// Use this for initialization
	void Start () {
		agent = this.GetComponent<UnityEngine.AI.NavMeshAgent>();
        anim = GetComponent<Animator>();
        anim.SetBool("isWalking", true);
        PickGoalLocation();
        lastGoal = transform.position;
	}

    void PickGoalLocation()
    {
        lastGoal = agent.destination;
        agent.SetDestination(GameEnvironmentManager.Singleton.GoalsLocation[Random.Range(0, GameEnvironmentManager.Singleton.GoalsLocation.Count)].transform.position);
    }

	
	// Update is called once per frame
	void Update ()
	{
		if (agent.remainingDistance < 1) //At the goal
        {
            PickGoalLocation();
        }

		for (int i = 0; i < GameEnvironmentManager.Singleton.ObstaclesList.Count; i++)
		{
			if (Vector3.Distance(GameEnvironmentManager.Singleton.ObstaclesList[i].transform.position, this.transform.position) < 1 && Random.Range(0, 100) < 5f * Time.deltaTime)
			{
				agent.SetDestination(lastGoal);
				Destroy(GameEnvironmentManager.Singleton.ObstaclesList[i]);
				GameEnvironmentManager.Singleton.RemoveObstacle(i);
				break;
			}
		}
	}
}
