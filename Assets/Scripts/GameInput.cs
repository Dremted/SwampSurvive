using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class GameInput : MonoBehaviour
{
    public static GameInput Instance { get; private set; }

    public event EventHandler<float> OnActiveScroll;
    public event EventHandler OnClickLeftButtonMouse;
    public event EventHandler<int> OnNumberPressed;

    PlayerAction playerActions;
    private void Awake()
    {
        Instance = this;

        playerActions = new PlayerAction();

        playerActions.Enable();

    }


    private void OnEnable()
    {
        playerActions.Player.ZoomCamera.performed += OnZoom;
        playerActions.Player.MouseClick.performed += MouseClick_performed;
        playerActions.Player.NumberKey.performed += NumberKey_performed;
    }


    private void OnDisable()
    {
        playerActions.Player.ZoomCamera.performed -= OnZoom;
        playerActions.Player.MouseClick.performed -= MouseClick_performed;
        playerActions.Player.NumberKey.performed -= NumberKey_performed;
    }

    private void OnZoom(InputAction.CallbackContext context)
    {
        float value = context.ReadValue<float>();
        OnActiveScroll?.Invoke(this, value);
    }


    private void MouseClick_performed(InputAction.CallbackContext context)
    {
        OnClickLeftButtonMouse?.Invoke(this, EventArgs.Empty);
    }

    private void NumberKey_performed(InputAction.CallbackContext context)
    {
        int index = (int)context.ReadValue<float>();
        OnNumberPressed?.Invoke(this, index);
    }

    public Vector2 GetMoveVectorNormalized()
    {
        Vector2 inValue = playerActions.Player.MoveCamera.ReadValue<Vector2>();
        Vector2 normalizeedValue = inValue.normalized;
        return normalizeedValue;
    }
}
