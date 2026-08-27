using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace FinkGames.PressShow
{
    [DisallowMultipleComponent]
    public sealed class ToggleArea : MonoBehaviour, IPointerClickHandler
    {
        public event Action OnPressed;

        public void OnPointerClick(PointerEventData eventData)
        {
            if (eventData == null)
                return;

            if (eventData.button != PointerEventData.InputButton.Left)
                return;

            OnPressed?.Invoke();
        }
    }
}