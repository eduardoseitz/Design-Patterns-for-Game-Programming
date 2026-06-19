using System.Collections.Generic;
using UnityEngine;

namespace JanesWorld
{
    [CreateAssetMenu(fileName = "NewGameEvent", menuName = "Janes World/Game Event")]
    public class Event : ScriptableObject
    {
        private List<EventListener> eventListeners = new();

        public void Register(EventListener listener)
        {
            eventListeners.Add(listener);
        }
        
        public void Unregister(EventListener listener)
        {
            eventListeners.Remove(listener);
        }

        public void Occurred(Item item)
        {
            for (int i = 0; i < eventListeners.Count; i++)
            {
                eventListeners[i].OnEventOccurs(item);
            }
        }
    }
}
