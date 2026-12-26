using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputHandler : MonoBehaviour
{
    private GameInput _input;

    public event Action<float> OnZoom;
    public event Action<bool> OnDragChanged;
    public event Action<Vector2> OnClick;
    // Event tanımlarına ekle:
    public event Action<Vector2> OnLeftDown;
    public event Action<Vector2> OnLeftUp;
    public event Action<Vector2> OnRightDown;





    public Vector2 PanInput => _input.Gameplay.Pan.ReadValue<Vector2>();
    public Vector2 PointerDelta => _input.Gameplay.PointerDelta.ReadValue<Vector2>();
    public Vector2 PointerPosition => _input.Gameplay.PointerPosition.ReadValue<Vector2>();

    private void Awake()
    {
        _input = new GameInput();
    }

    private void OnEnable()
    {
        _input.Gameplay.Zoom.performed += HandleZoom;
        _input.Gameplay.Drag.started += HandleDragStarted;
        _input.Gameplay.Drag.canceled += HandleDragCanceled;
        _input.Gameplay.Click.performed += HandleRightClick;
        _input.Gameplay.Click.started += HandleLeftDown;
        _input.Gameplay.Click.canceled += HandleLeftUp;
        _input.Gameplay.RightClick.started += HandleRightDown;
        EnableGameplayInput();
    }

    private void OnDisable()
    {
        DisableGameplayInput();

        _input.Gameplay.Zoom.performed -= HandleZoom;
        _input.Gameplay.Drag.started -= HandleDragStarted;
        _input.Gameplay.Drag.canceled -= HandleDragCanceled;
        _input.Gameplay.Click.performed -= HandleRightClick;
        _input.Gameplay.Click.started -= HandleLeftDown;
        _input.Gameplay.Click.canceled -= HandleLeftUp;
        _input.Gameplay.RightClick.started -= HandleRightDown;
    }

    private void HandleRightDown(InputAction.CallbackContext context)
    {
        OnRightDown?.Invoke(PointerPosition);
    }

    private void OnDestroy()
    {
        _input?.Dispose();
    }

    public void EnableGameplayInput() => _input.Gameplay.Enable();
    public void DisableGameplayInput() => _input.Gameplay.Disable();

    private void HandleZoom(InputAction.CallbackContext ctx)
    {
        float scrollY = ctx.ReadValue<Vector2>().y;
        if (!Mathf.Approximately(scrollY, 0f))
        {
            OnZoom?.Invoke(scrollY);
        }
    }

    private void HandleDragStarted(InputAction.CallbackContext ctx) => OnDragChanged?.Invoke(true);
    private void HandleDragCanceled(InputAction.CallbackContext ctx) => OnDragChanged?.Invoke(false);
    private void HandleLeftDown(InputAction.CallbackContext ctx) => OnLeftDown?.Invoke(PointerPosition);
    private void HandleLeftUp(InputAction.CallbackContext ctx) => OnLeftUp?.Invoke(PointerPosition);
    private void HandleRightClick(InputAction.CallbackContext ctx)
    {
        OnClick?.Invoke(PointerPosition);
    }
}