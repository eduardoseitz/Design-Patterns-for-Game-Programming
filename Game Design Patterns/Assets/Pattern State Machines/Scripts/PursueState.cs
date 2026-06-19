using UnityEngine;
using UnityEngine.AI;

namespace PatternStateMachines
{
    public class PursueNpcState : NpcState
    {
        #region Declarations

        private float runSpeed = 5f;

        #endregion

        #region NpcState Methods

        /// <summary>
        /// Constructor method for the NpcState class.
        /// </summary>
        public PursueNpcState(GameObject npc, NavMeshAgent agent, Animator anim, Transform player) : base(npc, agent, anim, player)
        {
            name = NPC_STATE_TYPE.PURSUE;
            this.agent.speed = runSpeed;
            this.agent.isStopped = false;
        }

        /// <summary>
        /// Enter stage method goes to the next state.
        /// </summary>
        protected override void Enter()
        {
            anim.SetTrigger("isRunning");
            base.Enter();
        }

        /// <summary>
        /// Stays in update state until needed.
        /// </summary>
        protected override void Update()
        {
            agent.SetDestination(player.position);
            if (agent.hasPath && CanAttackPlayer())
            {
                NextNpcState = new AttackNpcState(npc, agent, anim, player);
                stage = NPC_EVENT_TYPE.EXIT;
            }
            else if (!CanSeePlayer())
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
            anim.ResetTrigger("isRunning");
            base.Exit();
        }

        #endregion
    }
}