using UnityEngine;
using UnityEngine.Events;

namespace JanesWorld
{
    [System.Serializable]
    public class ItemEvent : UnityEvent<Item>
    {
        
    }
    
    public class EventListener : MonoBehaviour
    {
        public Event gameEvent;
        public ItemEvent eventResponse = new();

        private void OnEnable()
        {
            gameEvent.Register(this);
        }

        private void OnDisable()
        {
            gameEvent.Unregister(this);
        }

        public void OnEventOccurs(Item item)
        {
            eventResponse.Invoke(item);   
        }
    }
}
