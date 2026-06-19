using UnityEngine;
using UnityEngine.AI;

public class IdleState : State
{
   private float patrolStateChance = 10f;
   
   // Constructor method.
   public IdleState(GameObject _npc, NavMeshAgent _agent, Animator _anim, Transform _player) : base(_npc, _agent, _anim, _player)
   {
      name = STATE.IDLE;
   }

   public override void Enter()
   {
      anim.SetTrigger("isIdle");
      base.Enter();
   }

   public override void Update()
   {
      // Pursue player if can see them.
      if (CanSeePlayer())
      {
         nextState = new PursueState(npc, agent, anim, player);
         stage = EVENT.EXIT;
      }
      // Randomly break from update animation.
      else if (Random.Range(0, 100) < patrolStateChance)
      {
         nextState = new PatrolState(npc, agent, anim, player);
         stage = EVENT.EXIT;
      }
   }

   public override void Exit()
   {
      // Reset animation.
      anim.ResetTrigger("isIdle");
      base.Exit();
   }
}
