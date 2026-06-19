using UnityEngine;
using UnityEngine.AI;

public class IdleState : State
{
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
      // Randomly break from update animation.
      float patrolStateChance = 10f;
      if (Random.Range(0, 100) < patrolStateChance)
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
