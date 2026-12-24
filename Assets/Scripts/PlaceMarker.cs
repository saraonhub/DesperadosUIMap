using UnityEngine;
using UnityEngine.UI;
using TMPro;


namespace DesperadosMap
{
    public class PlaceMarker : MonoBehaviour
    {
        [SerializeField] PlaceData data;
        [SerializeField] Button waypointIconButton;
        [SerializeField] TMP_Text placeName;

        [SerializeField] GameObject playerIcon;

        PlaceCard card;

        void Awake()
        {
            card = FindFirstObjectByType<PlaceCard>(FindObjectsInactive.Include);
            placeName.text = data.placeName;

            GetComponent<Button>().onClick.AddListener(OnMarkerClick);
            waypointIconButton.onClick.AddListener(OnWaypointIconClick);
        }

        void OnEnable()
        {
            Waypoint.Changed += Refresh;
            Refresh(Waypoint.Current);

            PlayerLocation.Changed += RefreshPlayer;
            RefreshPlayer(PlayerLocation.Current);
        }

        void OnDisable()
        {
            Waypoint.Changed -= Refresh;
            PlayerLocation.Changed -= RefreshPlayer;
        }

        // klik na marker: otvori karticu
        void OnMarkerClick()
        {
            card.Show(data);
            
        }

        // klik na ikonicu waypointa: skini waypoint
        void OnWaypointIconClick()
        {
            Waypoint.Clear();
            waypointIconButton.gameObject.SetActive(false);   // sakrij ikonicu i ako je stanje bilo van sinhronizacije
        }

        // ikonica je vidljiva samo ako je ovo mesto trenutni waypoint
        void Refresh(PlaceData active)
        {
            waypointIconButton.gameObject.SetActive(active == data);
        }

        void RefreshPlayer(PlaceData at)
        {
         playerIcon.SetActive(at == data);
        }


    }
}