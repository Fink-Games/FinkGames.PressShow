using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace FinkGames.PressShow
{
    [DisallowMultipleComponent]
    public sealed class HoldArea : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
    {
        private readonly HashSet<int> activePointerIds = new();

        public bool IsHolding => activePointerIds.Count > 0;

        public event Action<bool> OnHoldingChanged;

        public void OnPointerDown(PointerEventData eventData)
        {
            if (eventData == null)
                return;

            bool wasHolding = IsHolding;

            activePointerIds.Add(eventData.pointerId);

            if (!wasHolding && IsHolding)
                OnHoldingChanged?.Invoke(true);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            ReleasePointer(eventData);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            ReleasePointer(eventData);
        }

        private void OnDisable()
        {
            if (!IsHolding)
                return;

            activePointerIds.Clear();
            OnHoldingChanged?.Invoke(false);
        }

        private void ReleasePointer(PointerEventData eventData)
        {
            if (eventData == null || !activePointerIds.Remove(eventData.pointerId))
                return;

            if (!IsHolding)
                OnHoldingChanged?.Invoke(false);
        }
    }
}