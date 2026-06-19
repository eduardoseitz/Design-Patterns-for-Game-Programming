using UnityEngine;
using UnityEngine.UI;

namespace JanesWorld
{
    public class SetPlantInfo : MonoBehaviour
    {
        public GameObject plantInfoPanel;
        public GameObject plantIcon;
        public Text plantName;
        public Text threatLevel;


        public void OpenPlantPanel()
        {
            plantInfoPanel.SetActive(true);
        }

        public void ClosePlantPanel()
        {
            plantInfoPanel.SetActive(false);
        }
    }
}
