using UnityEngine;
using UnityEngine.EventSystems;

namespace ClassicMobile
{
    // Attach to a UI Image with Raycast Target enabled on the right side of the screen.
    public class LookDragArea : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        public float sensitivity = 0.8f;
        Vector2 previous;

        public void OnBeginDrag(PointerEventData eventData) => previous = eventData.position;

        public void OnDrag(PointerEventData eventData)
        {
            Vector2 delta = (eventData.position - previous) * sensitivity;
            previous = eventData.position;
            MobileInput.SetLook(delta);
        }

        public void OnEndDrag(PointerEventData eventData) => MobileInput.ResetLook();
    }
}
