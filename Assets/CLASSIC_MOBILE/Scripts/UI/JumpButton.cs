using UnityEngine;
using UnityEngine.EventSystems;

namespace ClassicMobile
{
    // Attach to a UI Button or Image and implement IPointerDownHandler.
    public class JumpButton : MonoBehaviour, IPointerDownHandler
    {
        public void OnPointerDown(PointerEventData eventData) => MobileInput.PressJump();
    }
}
