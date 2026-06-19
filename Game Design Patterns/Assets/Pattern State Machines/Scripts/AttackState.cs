using UnityEngine;
using UnityEngine.AI;

namespace PatternStateMachines
{
    public class AttackNpcState : NpcState
    {
        #region Declarations

        private float rotationSpeed = 2f;
        private AudioSource shoot;

        #endregion

        #region NpcState Methods

        /// <summary>
        /// Constructor method for the NpcState class.
        /// </summary>
        public AttackNpcState(GameObject npc, NavMeshAgent agent, Animator anim, Transform player) : base(npc, agent, anim, player)
        {
            name = NPC_STATE_TYPE.ATTACK;
            shoot = npc.GetComponent<AudioSource>();
        }

        /// <summary>
        /// Enter stage method goes to the next state.
        /// </summary>
        protected override void Enter()
        {
            anim.SetTrigger("isShooting");
            agent.isStopped = true;
            shoot.Play();
            base.Enter();
        }

        /// <summary>
        /// Stays in update state until needed.
        /// </summary>
        protected override void Update()
        {
            // Calculate if near the player.
            Vector3 direction = player.transform.position - npc.transform.position;

            // Make sure npc doesn't tilt.
            direction.y = 0;

            // Make npc face player.
            npc.transform.rotation = Quaternion.Slerp(npc.transform.rotation, Quaternion.LookRotation(direction), rotationSpeed * Time.deltaTime);

            // Go to idle if can't see the player anymore.
            if (!CanAttackPlayer())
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
            anim.ResetTrigger("isShooting");
            shoot.Stop();
            base.Exit();
        }

        #endregion
    }
}