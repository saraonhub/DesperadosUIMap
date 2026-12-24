using System;

namespace DesperadosMap
{
    public static class Waypoint
    {
        public static PlaceData Current { get; private set; }

        public static event Action<PlaceData> Changed;

        public static void Clear()
{
    Current = null;
    Changed?.Invoke(null);
}
        public static void Toggle(PlaceData place)
        {
            Current = (Current == place) ? null : place;
            Changed?.Invoke(Current);
        }
    }
}