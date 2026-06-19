using UnityEngine;
using UnityEngine.AI;

namespace PatternStateMachines
{
    public class IdleNpcState : NpcState
    {
        #region NpcState Methods

        /// <summary>
        /// Constructor method for the NpcState class.
        /// </summary>
        public IdleNpcState(GameObject npc, NavMeshAgent agent, Animator anim, Transform player) : base(npc, agent, anim, player)
        {
            name = NPC_STATE_TYPE.IDLE;
        }
        
        /// <summary>
        /// Enter stage method goes to the next state.
        /// </summary>
        protected override void Enter()
        {
            anim.SetTrigger("isIdle");
            base.Enter();
        }

        /// <summary>
        /// Stays in update state until needed.
        /// </summary>
        protected override void Update()
        {
            // Pursue player if can see them.
            if (CanSeePlayer())
            {
                NextNpcState = new PursueNpcState(npc, agent, anim, player);
                stage = NPC_EVENT_TYPE.EXIT;
            }
            // Randomly break from update animation.
            else if (Random.Range(0, 1000) < PATROL_STATE_CHANCE)
            {
                NextNpcState = new PatrolNpcState(npc, agent, anim, player);
                stage = NPC_EVENT_TYPE.EXIT;
            }
        }

        /// <summary>
        /// Exit state when done.
        /// </summary>
        protected override void Exit()
        {
            // Reset animation.
            anim.ResetTrigger("isIdle");
            base.Exit();
        }
    }

    #endregion
}
