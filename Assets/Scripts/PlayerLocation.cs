using System;

namespace DesperadosMap
{
    public static class PlayerLocation
    {
        public static PlaceData Current { get; private set; }

        public static event Action<PlaceData> Changed;

        public static void Set(PlaceData place)
        {
            if (Current == place) return;
            Current = place;
            Changed?.Invoke(Current);
        }
    }
}