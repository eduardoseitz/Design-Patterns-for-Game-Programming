using UnityEngine;
using UnityEngine.AI;


public class PatrolState : State
{
    private int currentIndex = -1;
    private float patrolSpeed = 2f;
    
    public PatrolState(GameObject _npc, NavMeshAgent _agent, Animator _anim, Transform _player) : base(_npc, _agent, _anim, _player)
    {
        name = STATE.PATROL;
        agent.speed = patrolSpeed;
        agent.isStopped = false;
    }
    
    public override void Enter()
    {
        anim.SetTrigger("isWalking");
        
        // Check closest checkpoint.
        currentIndex = 0;
        for (int i = 0; i < GameEnvironment.Singleton.Checkpoints.Count; i++)
        {
            if (Vector3.Distance(npc.transform.position, GameEnvironment.Singleton.Checkpoints[currentIndex].transform.position) < Vector3.Distance(npc.transform.position, GameEnvironment.Singleton.Checkpoints[i].transform.position))
            {
                currentIndex = i - 1;
            }
        }
        base.Enter();
    }

    public override void Update()
    {
        // Walk around waypoints
        if (agent.remainingDistance < 1)
        {
            // If at last checkpoint.
            if (currentIndex >= GameEnvironment.Singleton.Checkpoints.Count - 1)
                currentIndex = 0;
            // Else go to next checkpoint.
            else
                currentIndex++;

            // Walk towards checkpoint.
            agent.SetDestination(GameEnvironment.Singleton.Checkpoints[currentIndex].transform.position);
        }
        
        // Pursue player if can see them.
        if (CanSeePlayer())
        {
            nextState = new PursueState(npc, agent, anim, player);
            stage = EVENT.EXIT;
        }
    }

    public override void Exit()
    {
        // Reset animation.
        anim.ResetTrigger("isWalking");
        base.Exit();
    }
}
