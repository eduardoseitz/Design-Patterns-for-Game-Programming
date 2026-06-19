using UnityEngine;
using UnityEngine.UI;

namespace JanesWorld
{
    public class Item : MonoBehaviour
    {
        public string screenName = "Item";
        public Event itemDropEvent;
        public Event itemPickUpEvent;
        public Image itemRadarImage;
        
        private void OnEnable()
        {
            itemDropEvent.Occurred(this);
        }
        
        private void OnDisable()
        {
            itemPickUpEvent.Occurred(this);
        }

        private void OnCollisionEnter(Collision other)
        {
            if (other.gameObject.CompareTag("Player"))
            {
                enabled = false;
            }
        }
    }
}
