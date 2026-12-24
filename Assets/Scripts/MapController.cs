using UnityEngine;
using UnityEngine.InputSystem;

namespace DesperadosMap
{
    public class MapController : MonoBehaviour
    {
        [SerializeField] InputActionReference zoomInput;
        [SerializeField] InputActionReference resetInput;
        [SerializeField] InputActionReference panInput;

        [SerializeField] RectTransform map;
        [SerializeField] Canvas canvas;

        [SerializeField] float minZoom = 1f;
        [SerializeField] float maxZoom = 2.5f;
        [SerializeField] float zoomSpeed = 0.1f;
        [SerializeField] float smoothTime = 0.1f;

        float targetZoom;
        Vector2 targetPosition;
        Vector2 positionVelocity;
        float zoomVelocity;

        Camera UiCamera =>
            canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;

        void Awake()
        {
            targetZoom = map.localScale.x;
            targetPosition = map.anchoredPosition;
        }

        void OnEnable()
        {
            if (zoomInput != null)
            {
                zoomInput.action.Enable();
                zoomInput.action.performed += OnZoom;
            }
            if (resetInput != null)
            {
                resetInput.action.Enable();
                resetInput.action.performed += OnReset;
            }
            if (panInput != null)
            {
                panInput.action.Enable();
            }
        }

        void OnDisable()
        {
            if (zoomInput != null)
            {
                zoomInput.action.Disable();
                zoomInput.action.performed -= OnZoom;
            }
            if (resetInput != null)
            {
                resetInput.action.Disable();
                resetInput.action.performed -= OnReset;
            }
            if (panInput != null)
            {
                panInput.action.Disable();
            }
        }

        void OnZoom(InputAction.CallbackContext context)
        {
            float scroll = context.ReadValue<float>();
            if (Mathf.Approximately(scroll, 0f)) return;

            Vector2 mouseScreen = Mouse.current.position.ReadValue();
            RectTransformUtility.ScreenPointToLocalPointInRectangle(map, mouseScreen, UiCamera, out Vector2 localBefore);

            float oldZoom = targetZoom;
            float factor = 1f + Mathf.Sign(scroll) * zoomSpeed;
            targetZoom = Mathf.Clamp(targetZoom * factor, minZoom, maxZoom);

            float zoomRatio = targetZoom / oldZoom;
            Vector2 localOffset = localBefore * (zoomRatio - 1f);
            targetPosition -= localOffset * oldZoom;

            targetPosition = ClampPosition(targetPosition, targetZoom);
        }

        void OnReset(InputAction.CallbackContext context)
        {
            targetZoom = 1f;
            targetPosition = Vector2.zero;
        }

        Vector2 ClampPosition(Vector2 position, float zoom)
        {
            RectTransform viewport = (RectTransform)map.parent;

            Vector2 maxOffset = (map.rect.size * zoom - viewport.rect.size) / 2f;
            maxOffset = Vector2.Max(maxOffset, Vector2.zero);

            position.x = Mathf.Clamp(position.x, -maxOffset.x, maxOffset.x);
            position.y = Mathf.Clamp(position.y, -maxOffset.y, maxOffset.y);
            return position;
        }

        void Update()
        {
            bool isDragging = panInput != null && panInput.action.IsPressed();

            if (isDragging)
            {
                Vector2 delta = Mouse.current.delta.ReadValue() / canvas.scaleFactor;
                targetPosition += delta;
                targetPosition = ClampPosition(targetPosition, targetZoom);   // NOVO
            }

            float newZoom = Mathf.SmoothDamp(map.localScale.x, targetZoom, ref zoomVelocity, smoothTime);
            map.localScale = new Vector3(newZoom, newZoom, 1f);

            if (isDragging)
            {
                map.anchoredPosition = targetPosition;
                positionVelocity = Vector2.zero;
            }
            else
            {
                map.anchoredPosition = Vector2.SmoothDamp(map.anchoredPosition, targetPosition, ref positionVelocity, smoothTime);
            }

            map.anchoredPosition = ClampPosition(map.anchoredPosition, map.localScale.x);
        }
    }
}