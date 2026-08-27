using System;
using UnityEngine;

namespace FinkGames.PressShow
{
    [DisallowMultipleComponent]
    public sealed class PressShowController : MonoBehaviour
    {
        [SerializeField] private HoldArea holdArea;
        [SerializeField] private ToggleArea toggleArea;

        private bool isSubscribed;

        public bool IsOpen { get; private set; }

        public bool IsHolding =>
            holdArea != null &&
            holdArea.IsHolding;

        public event Action OnOpened;
        public event Action OnClosed;
        public event Action<bool> OnStateChanged;

        private void OnEnable()
        {
            Subscribe();
        }

        private void OnDisable()
        {
            SetOpen(false);
            Unsubscribe();
        }

        public void SetAreas(
            HoldArea newHoldArea,
            ToggleArea newToggleArea)
        {
            bool shouldResubscribe = isActiveAndEnabled;

            Unsubscribe();
            SetOpen(false);

            holdArea = newHoldArea;
            toggleArea = newToggleArea;

            if (shouldResubscribe)
                Subscribe();
        }

        private void Subscribe()
        {
            if (isSubscribed)
                return;

            if (holdArea == null || toggleArea == null)
                return;

            holdArea.OnHoldingChanged += HandleHoldingChanged;
            toggleArea.OnPressed += HandleTogglePressed;

            isSubscribed = true;
        }

        private void Unsubscribe()
        {
            if (!isSubscribed)
                return;

            if (holdArea != null)
                holdArea.OnHoldingChanged -= HandleHoldingChanged;

            if (toggleArea != null)
                toggleArea.OnPressed -= HandleTogglePressed;

            isSubscribed = false;
        }

        private void HandleHoldingChanged(bool isHolding)
        {
            if (!isHolding)
                SetOpen(false);
        }

        private void HandleTogglePressed()
        {
            if (!IsHolding)
                return;

            SetOpen(!IsOpen);
        }

        private void SetOpen(bool value)
        {
            if (IsOpen == value)
                return;

            IsOpen = value;

            if (IsOpen)
                OnOpened?.Invoke();
            else
                OnClosed?.Invoke();

            OnStateChanged?.Invoke(IsOpen);
        }
    }
}