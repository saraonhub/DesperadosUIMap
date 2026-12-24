using UnityEngine.UI;
using TMPro;
using UnityEngine;

namespace DesperadosMap
{
    public class PlaceEntryView : MonoBehaviour
    {
        [SerializeField] Image icon;
        [SerializeField] TMP_Text label;

        public void SetUp(PlaceEntry placeEntry)
        {
            icon.sprite = placeEntry.icon;
            label.text = placeEntry.label;
        }
    }
}