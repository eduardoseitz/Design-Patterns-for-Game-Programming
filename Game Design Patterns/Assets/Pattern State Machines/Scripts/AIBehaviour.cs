using UnityEngine;
using UnityEngine.AI;

namespace PatternStateMachines
{
    public class AIBehaviour : MonoBehaviour
    {
        #region Declarations

        private NavMeshAgent agent;
        private Animator anim;
        public Transform player;
        private NpcState _currentNpcState;

        #endregion

        #region MonoBehaviour Methods

        /// <summary>
        /// Start is called once before the first execution of Update after the MonoBehaviour is created.
        /// </summary>
        private void Start()
        {
            agent = GetComponent<NavMeshAgent>();
            anim = GetComponent<Animator>();
            _currentNpcState = new IdleNpcState(gameObject, agent, anim, player);
        }

        /// <summary>
        /// Update is called once per frame.
        /// </summary>
        private void Update()
        {
            _currentNpcState = _currentNpcState.Process();
        }

        #endregion
    }
}
