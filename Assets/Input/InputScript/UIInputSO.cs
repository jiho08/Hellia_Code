using System;
using UnityEngine;
using UnityEngine.InputSystem;

[CreateAssetMenu(fileName = "UIInputSO", menuName = "SO/Input/UIInputSO")]
public class UIInputSO : ScriptableObject, Controls.IUIActions
{
    public event Action EscapeEvent;
    public event Action AnyKeyEvent;

    private Controls _controls;
    
    private void OnEnable()
    {
        if (_controls == null)
        {
            _controls = new Controls();
            _controls.UI.SetCallbacks(this);
        }
        
        _controls.UI.Enable();
    }

    private void OnDisable()
    {
        _controls.UI.Disable();
    }

    public void OnEscape(InputAction.CallbackContext context)
    {
        if (context.performed)
            EscapeEvent?.Invoke();
    }

    public void OnAnyKey(InputAction.CallbackContext context)
    {
        if (context.performed)
            AnyKeyEvent?.Invoke();
    }
}