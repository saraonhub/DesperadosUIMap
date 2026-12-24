using UnityEngine;

namespace DesperadosMap{
public class PlayerStart : MonoBehaviour
{
     [SerializeField] PlaceData startPlace;

        void Awake()
        {
            PlayerLocation.Set(startPlace);
        }
}

}