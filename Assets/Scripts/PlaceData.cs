using System.Collections.Generic;
using UnityEngine;

namespace DesperadosMap
{
    public enum PlaceType { City, Ranch }

    [System.Serializable]
    public class PlaceEntry
    {
        public Sprite icon;
        public string label;
    }
    [CreateAssetMenu(fileName = "PlaceData", menuName = "Scriptable Objects/PlaceData")]

    public class PlaceData : ScriptableObject
    {
        public string placeName;
        public PlaceType type;
        public Sprite image;
        public List<PlaceEntry> services;
        public List<PlaceEntry> activities;
    }

}