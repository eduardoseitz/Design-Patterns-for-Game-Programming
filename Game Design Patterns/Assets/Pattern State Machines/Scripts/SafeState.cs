using UnityEngine;
using UnityEngine.AI;

namespace PatternStateMachines
{
    public class SafeNpcState : NpcState
    {
        #region NpcState Methods

        /// <summary>
        /// Constructor method for the NpcState class.
        /// </summary>
        public SafeNpcState(GameObject npc, NavMeshAgent agent, Animator anim, Transform player) : base(npc, agent, anim, player)
        {
            name = NPC_STATE_TYPE.SAFE;
            this.agent.speed = RUN_SPEED;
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
            agent.SetDestination(GameEnvironmentManager.Singleton.Safe.transform.position);

            if (Vector3.Distance(npc.transform.position, GameEnvironmentManager.Singleton.Safe.transform.position) <
                SAFE_DISTANCE)
            {
                NextNpcState = new IdleNpcState(npc, agent, anim, player);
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
    }

    #endregion
}
