using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace DesperadosMap
{
    public class PlaceCard : MonoBehaviour
    {
        [SerializeField] TMP_Text nameText;
        [SerializeField] Image placeImage;
        [SerializeField] Transform servicesContainer;
        [SerializeField] Transform activitiesContainer;
        [SerializeField] PlaceEntryView entryPrefab;
        [SerializeField] InputActionReference waypointInput;   
        [SerializeField] InputActionReference fastTravelInput;
        [SerializeField] AudioSource click;
        [SerializeField] Button fastTravelButton;

        PlaceData current;

        public void Show(PlaceData data)
        {
            current = data;
            RefreshFastTravel();

            nameText.text = data.placeName;
            placeImage.sprite = data.image;

            Fill(servicesContainer, data.services);
            Fill(activitiesContainer, data.activities);

            gameObject.SetActive(true);

            click.Play();
        }

        void Fill(Transform container, List<PlaceEntry> entries)
        {
            foreach (Transform child in container)
                Destroy(child.gameObject);

            foreach (PlaceEntry entry in entries)
            {
                PlaceEntryView view = Instantiate(entryPrefab, container);
                view.SetUp(entry);
            }
        }

        public void Hide()
        {
            click.Play();
            gameObject.SetActive(false);
        }

        public void ToggleWaypoint()
        {
            if (current != null) {
                Waypoint.Toggle(current);
                click.Play();
            }
        }

        void OnEnable()
        {
            waypointInput.action.Enable();
            waypointInput.action.performed += OnWaypointKey;

            fastTravelInput.action.Enable();
            fastTravelInput.action.performed += OnFastTravelKey;
            PlayerLocation.Changed += OnPlayerMoved;
        }

        void OnDisable()
        {
            waypointInput.action.performed -= OnWaypointKey;
            fastTravelInput.action.performed -= OnFastTravelKey;
            PlayerLocation.Changed -= OnPlayerMoved;
        }

        void OnWaypointKey(InputAction.CallbackContext ctx)
        {
            ToggleWaypoint();
        }

         void OnFastTravelKey(InputAction.CallbackContext ctx)
        {
            FastTravel();
        }

        public void FastTravel() {
            if (current == null || PlayerLocation.Current == current) return;
            PlayerLocation.Set(current);
            click.Play();
        }

        void OnPlayerMoved(PlaceData at)
        {
            RefreshFastTravel();
        }

        void RefreshFastTravel()
        {
            fastTravelButton.interactable = current != null && PlayerLocation.Current != current;
        }



    }
}