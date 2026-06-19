using UnityEngine;
using UnityEngine.AI;


public class PatrolState : State
{
    private int currentIndex = -1;
    
    public PatrolState(GameObject _npc, NavMeshAgent _agent, Animator _anim, Transform _player) : base(_npc, _agent, _anim, _player)
    {
        name = STATE.PATROL;
        agent.speed = 2;
        agent.isStopped = false;
    }
    
    public override void Enter()
    {
        anim.SetTrigger("isWalking");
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
    }

    public override void Exit()
    {
        // Reset animation.
        anim.ResetTrigger("isWalking");
        base.Exit();
    }
}
