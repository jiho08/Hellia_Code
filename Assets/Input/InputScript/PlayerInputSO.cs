using System;
using UnityEngine;
using UnityEngine.InputSystem;

[CreateAssetMenu(fileName = "PlayerInputSO", menuName = "SO/Input/PlayerInputSO")]
public class PlayerInputSO : ScriptableObject, Controls.IPlayerActions
{
    public event Action JumpEvent;
    public event Action DashEvent;
    public event Action CatchEvent;
    public event Action InteractEvent;

    public bool isJumpKeyPressed;
    public bool isCatchKeyPressed;

    public Vector2 InputMovement { get; private set; }
    
    public Controls _controls;

    private void OnEnable()
    {
        if (_controls == null)
        {
            _controls = new Controls();
            _controls.Player.SetCallbacks(this);
        }

        _controls.Player.Enable();
    }

    public void SetAction(bool isActive)
    {
        if (isActive)
            _controls.Player.Enable();
        else 
            _controls.Player.Disable();
    }

    private void OnDisable()
    {
        _controls.Player.Disable();
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        InputMovement = context.ReadValue<Vector2>();
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            isJumpKeyPressed = true;
            JumpEvent?.Invoke();
        }

        if (context.canceled)
            isJumpKeyPressed = false;
    }

    public void OnDash(InputAction.CallbackContext context)
    {
        if (context.performed)
            DashEvent?.Invoke();
    }

    public void OnCatch(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            isCatchKeyPressed = true;
            CatchEvent?.Invoke();
        }
        
        if (context.canceled)
            isCatchKeyPressed = false;
    }

    public void OnInteraction(InputAction.CallbackContext context)
    {
        if (context.performed)
            InteractEvent?.Invoke();
    }
}