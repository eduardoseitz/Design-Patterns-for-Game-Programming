using UnityEngine;
using UnityEngine.AI;

public class State
{
    public enum STATE
    {
        IDLE,
        PATROL,
        PURSUE,
        ATTACK,
        SLEEP
    }

    public enum EVENT
    {
        ENTER,
        UPDATE,
        EXIT
    }

    public STATE name;
    protected EVENT stage;
    protected GameObject npc;
    protected NavMeshAgent agent;
    protected Animator anim;
    protected Transform player;
    protected State nextState;

    private float visDist = 20f;
    private float visAngle = 180f;
    private float shootDist = 10f;

    // Constructor method.
    public State(GameObject _npc, NavMeshAgent _agent, Animator _anim, Transform _player)
    {
        stage = EVENT.ENTER;
        npc = _npc;
        agent = _agent;
        anim = _anim;
        player = _player;
    }
    
    // Enter stage method goes to the next state.
    public virtual void Enter()
    {
        stage = EVENT.UPDATE;
    }
    
    // Stays in update until needed.
    public virtual void Update()
    {
        stage = EVENT.UPDATE;
    }
    
    // Exit stage method.
    public virtual void Exit()
    {
        stage = EVENT.EXIT;
    }

    public State Process()
    {
        switch (stage)
        {
            case EVENT.ENTER:
                Enter();
                break;
            case EVENT.UPDATE:
                Update();
                break;
            case EVENT.EXIT:
                Exit();
                return nextState;
        }

        return this;
    }

    public bool CanSeePlayer()
    {
        // Calculate if near the player.
        Vector3 direction = player.transform.position - npc.transform.position;
        
        // Calculate if player in line of sight.
        float angle = Vector3.Angle(direction, npc.transform.forward);

        return direction.magnitude < visDist && angle < visAngle;
    }

    public bool CanAttackPlayer()
    {
        // Calculate if near the player.
        Vector3 direction = player.transform.position - npc.transform.position;

        return direction.magnitude < shootDist;
    }
}
