using UnityEngine;
using UnityEngine.AI;

public class AttackState : State
{
    private float rotationSpeed = 2f;
    private AudioSource shoot;
    
    // Constructor method.
    public AttackState(GameObject _npc, NavMeshAgent _agent, Animator _anim, Transform _player) : base(_npc, _agent, _anim, _player)
    {
        name = STATE.ATTACK;
        shoot = npc.GetComponent<AudioSource>();
    }

    public override void Enter()
    {
        anim.SetTrigger("isShooting");
        agent.isStopped = true;
        shoot.Play();
        base.Enter();
    }

    public override void Update()
    {
        // Calculate if near the player.
        Vector3 direction = player.transform.position - npc.transform.position;
        
        // Calculate if player in line of sight.
        float angle = Vector3.Angle(direction, npc.transform.forward);
        
        // Make sure npc doesn't tilt.
        direction.y = 0;
        
        // Make npc face player.
        npc.transform.rotation = Quaternion.Slerp(npc.transform.rotation, Quaternion.LookRotation(direction), rotationSpeed * Time.deltaTime);

        // Go to idle if can't see the player anymore.
        if (!CanAttackPlayer())
        {
            nextState = new IdleState(npc, agent, anim, player);
            stage = EVENT.EXIT;
        }
    }

    public override void Exit()
    {
        // Reset animation.
        anim.ResetTrigger("isShooting");
        shoot.Stop();
        base.Exit();
    }
}