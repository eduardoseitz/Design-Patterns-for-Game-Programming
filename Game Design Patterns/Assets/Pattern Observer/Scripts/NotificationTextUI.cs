using TMPro;
using UnityEngine;

namespace JanesWorld
{
    public class NotificationTextUI : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI itemNotificationText;
        [SerializeField] private float showItemNotificationForSeconds = 2f;

        private void Start()
        {
            HideItemNotification();
        }

        public void ItemPickedUp(Item item)
        {
            //Debug.Log($"Item {item.gameObject.name} picked up.");
            ShowItemNotification($"{item.screenName} was picked up!");
        }

        private void ShowItemNotification(string message)
        {
            CancelInvoke(nameof(HideItemNotification));
            itemNotificationText.text = message;
            Invoke(nameof(HideItemNotification), showItemNotificationForSeconds);
        }

        private void HideItemNotification()
        {
            itemNotificationText.text = string.Empty;
        }
    }
}
