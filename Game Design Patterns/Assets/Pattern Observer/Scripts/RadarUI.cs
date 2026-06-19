using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

namespace JanesWorld
{
    public class RadarObject
    {
        public Image Icon { get; set; }
        public GameObject Owner { get; set; }
    }

    public class RadarUI : MonoBehaviour
    {
        [SerializeField] private Transform playerPos;
        
        private float _mapScale = 2.0f;
        private static List<RadarObject> _radObjects = new();

        private void LateUpdate()
        {
            DrawRadarDots();
        }

        public void ItemDropped(Item item)
        {
            //Debug.Log($"Item {item.gameObject.name} dropped.");
            RegisterRadarObject(item.gameObject, item.itemRadarImage);
        }
        
        public void ItemPickedUp(Item item)
        {
            //Debug.Log($"Item {item.gameObject.name} picked up.");
            RemoveRadarObject(item.gameObject);
            Destroy(item.gameObject);
        }

        private static void RegisterRadarObject(GameObject o, Image i)
        {
            Image image = Instantiate(i);
            _radObjects.Add(new RadarObject { Owner = o, Icon = image });
        }

        private static void RemoveRadarObject(GameObject o)
        {
            List<RadarObject> newList = new();
            for (int i = 0; i < _radObjects.Count; i++)
            {
                if (_radObjects[i].Owner == o)
                    Destroy(_radObjects[i].Icon);
                else
                    newList.Add(_radObjects[i]);
            }

            _radObjects.RemoveRange(0, _radObjects.Count);
            _radObjects.AddRange(newList);
        }

        private void DrawRadarDots()
        {
            foreach (RadarObject ro in _radObjects)
            {
                Vector3 radarPos = ro.Owner.transform.position - playerPos.position;
                float distToObject = Vector3.Distance(playerPos.position, ro.Owner.transform.position) * _mapScale;
                float deltaY = Mathf.Atan2(radarPos.x, radarPos.z) * Mathf.Rad2Deg - 270 - playerPos.eulerAngles.y;
                radarPos.x = distToObject * Mathf.Cos(deltaY * Mathf.Deg2Rad) * -1;
                radarPos.z = distToObject * Mathf.Sin(deltaY * Mathf.Deg2Rad);

                ro.Icon.transform.SetParent(this.transform);
                RectTransform rt = this.GetComponent<RectTransform>();
                //Debug.Log(rt.pivot);
                ro.Icon.transform.position = new Vector3(radarPos.x + rt.pivot.x, radarPos.z + rt.pivot.y, 0) + this.transform.position;
            }
        }
    }
}
