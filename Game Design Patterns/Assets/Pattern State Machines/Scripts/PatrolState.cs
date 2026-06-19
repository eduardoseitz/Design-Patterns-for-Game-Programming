using UnityEngine;
using UnityEngine.AI;


namespace PatternStateMachines
{
    public class PatrolNpcState : NpcState
    {

        #region Declarations

        private int currentIndex = -1;

        #endregion

        #region NpcState Methods

        /// <summary>
        /// Constructor method for the NpcState class.
        /// </summary>
        public PatrolNpcState(GameObject npc, NavMeshAgent agent, Animator anim, Transform player) : base(npc, agent, anim, player)
        {
            name = NPC_STATE_TYPE.PATROL;
            this.agent.speed = PATROL_SPEED;
            this.agent.isStopped = false;
        }
        
        /// <summary>
        /// Enter stage method goes to the next state.
        /// </summary>
        protected override void Enter()
        {
            anim.SetTrigger("isWalking");

            // Check closest checkpoint.
            currentIndex = 0;
            for (int i = 0; i < GameEnvironmentManager.Singleton.Checkpoints.Count; i++)
            {
                if (Vector3.Distance(npc.transform.position,
                        GameEnvironmentManager.Singleton.Checkpoints[currentIndex].transform.position) <
                    Vector3.Distance(npc.transform.position,
                        GameEnvironmentManager.Singleton.Checkpoints[i].transform.position))
                {
                    currentIndex = i - 1;
                }
            }

            base.Enter();
        }

        /// <summary>
        /// Stays in update state until needed.
        /// </summary>
        protected override void Update()
        {
            // Flee player if surprised
            if (IsPlayerSneaking())
            {
                NextNpcState = new SafeNpcState(npc, agent, anim, player);
                stage = NPC_EVENT_TYPE.EXIT;
            }
            // Pursue player if can see them.
            else if (CanSeePlayer())
            {
                NextNpcState = new PursueNpcState(npc, agent, anim, player);
                stage = NPC_EVENT_TYPE.EXIT;
            }
            // Walk around waypoints
            else if (agent.remainingDistance < 1)
            {
                // If at last checkpoint.
                if (currentIndex >= GameEnvironmentManager.Singleton.Checkpoints.Count - 1)
                    currentIndex = 0;
                // Else go to next checkpoint.
                else
                    currentIndex++;

                // Walk towards checkpoint.
                agent.SetDestination(GameEnvironmentManager.Singleton.Checkpoints[currentIndex].transform.position);
            }
        }

        /// <summary>
        /// Exit state when done.
        /// </summary>
        protected override void Exit()
        {
            // Reset animation.
            anim.ResetTrigger("isWalking");
            base.Exit();
        }

        #endregion
    }
}
