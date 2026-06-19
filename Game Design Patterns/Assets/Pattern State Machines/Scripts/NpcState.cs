using System;
using UnityEngine;
using UnityEngine.AI;

namespace PatternStateMachines
{
    public class NpcState
    {

        #region Declarations

        internal const float VISION_DISTANCE = 20f;
        internal const float VISION_ANGLE = 100f;
        internal const float SHOOT_DISTANCE_FROM_PLAYER = 10f;
        internal const float PLAYER_SNEAKING_DISTANCE = 2f;
        internal const float RUN_SPEED = 5f;
        internal const float SAFE_DISTANCE = 2;
        internal const float PATROL_STATE_CHANCE = 10f;
        internal const float PATROL_SPEED = 2f;
        
        protected NPC_STATE_TYPE name;
        protected NPC_EVENT_TYPE stage;
        protected GameObject npc;
        protected NavMeshAgent agent;
        protected Animator anim;
        protected Transform player;
        
        private NpcState _lastNpcState;
        private NpcState _nextNpcState;
        
        #endregion

        #region Getters and Setters

        public NpcState LastNpcState => _lastNpcState;

        protected NpcState NextNpcState
        {
            get => _nextNpcState;
            set
            {
                _lastNpcState = _nextNpcState;
                _nextNpcState = value;
            }
        }
        
        #endregion

        #region NPC State Methods

        /// <summary>
        /// Constructor method for the NpcState class.
        /// </summary>
        protected NpcState(GameObject npc, NavMeshAgent agent, Animator anim, Transform player)
        {
            stage = NPC_EVENT_TYPE.ENTER;
            this.npc = npc;
            this.agent = agent;
            this.anim = anim;
            this.player = player;
        }

        /// <summary>
        /// Enter stage method goes to the next state.
        /// </summary>
        protected virtual void Enter()
        {
            stage = NPC_EVENT_TYPE.UPDATE;
        }

        /// <summary>
        /// Stays in update state until needed.
        /// </summary>
        protected virtual void Update()
        {
            stage = NPC_EVENT_TYPE.UPDATE;
        }

        /// <summary>
        /// Exit state when done.
        /// </summary>
        protected virtual void Exit()
        {
            stage = NPC_EVENT_TYPE.EXIT;
        }
        /// <summary>
        /// Process which state should go to next.
        /// </summary>
        public NpcState Process()
        {
            switch (stage)
            {
                case NPC_EVENT_TYPE.ENTER:
                    Enter();
                    break;
                case NPC_EVENT_TYPE.UPDATE:
                    Update();
                    break;
                case NPC_EVENT_TYPE.EXIT:
                    Exit();
                    return NextNpcState;
                default:
                    throw new ArgumentOutOfRangeException();
            }

            return this;
        }

        #endregion

        #region Helper Methods

        protected bool CanSeePlayer()
        {
            // Calculate vector to player.
            Vector3 direction = player.transform.position - npc.transform.position;

            // Calculate if player in line of sight.
            float angle = Vector3.Angle(direction, npc.transform.forward);

            return direction.magnitude < VISION_DISTANCE && angle < VISION_ANGLE;
        }

        protected bool IsPlayerSneaking()
        {
            // Calculate vector to player.
            Vector3 direction = player.transform.position - npc.transform.position;

            // Calculate if player in back.
            float angle = Vector3.Angle(direction, -npc.transform.forward);

            float playerDistance = Vector3.Distance(npc.transform.position, player.transform.position);

            return direction.magnitude < VISION_DISTANCE && angle < 360 - VISION_ANGLE && playerDistance < 5f;
        }

        protected bool CanAttackPlayer()
        {
            // Calculate vector to player.
            Vector3 direction = player.transform.position - npc.transform.position;

            return direction.magnitude < SHOOT_DISTANCE_FROM_PLAYER;
        }

        #endregion
        
    }
}
