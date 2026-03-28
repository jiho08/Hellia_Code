using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class KeyBindingButton : VisualElement
{
    public new class UxmlFactory : UxmlFactory<KeyBindingButton, UxmlTraits>
    {
    }

    private readonly string _jsonPath = "KeyBinding.json";
    public string SavePath => Path.Combine(Application.persistentDataPath, _jsonPath);

    private readonly Label _keyNameLabel;
    private readonly Button _keyBindingButton;
    public Controls Controls { get; set; }

    private string _keyBinding;

    public string KeyBinding
    {
        get => _keyBinding;
        set
        {
            _keyBinding = value;
            _keyNameLabel.text = _keyBinding;
        }
    }

    private KeyTypes _keyType;

    public KeyTypes KeyType
    {
        get => _keyType;
        set => _keyType = value;
    }

    private InputAction _action;
    private int _bindingIndex;

    // public event Action OnKeyBindingChangedEvent;
    // public event Action OnKeyBindingCanceledEvent;

    private bool _isListening = false;
    private InputActionRebindingExtensions.RebindingOperation _rebindOperation;
    public string PreviousKey { get; set; }

    public KeyBindingButton()
    {
        var visualTree = Resources.Load<VisualTreeAsset>("CustomControl/KeyBindingButton");
        visualTree.CloneTree(this);

        var styleSheet = Resources.Load<StyleSheet>("CustomControl/KeyBindingButton");
        styleSheets.Add(styleSheet);

        _keyNameLabel = this.Q<Label>("KeyName");
        _keyBindingButton = this.Q<Button>("KeyButton");

        _keyBindingButton.clickable.clicked += HandleKeyBindingButtonClicked;
        _keyBindingButton.RegisterCallback<FocusOutEvent>(FocusOutEvent);
    }

    public void InitializeKeyBindingButton(Controls controls)
    {
        Controls = controls;

        _action = Controls.Player.Move;
        _bindingIndex = 0;

        switch (_keyType)
        {
            case KeyTypes.MoveUp:
                _action = Controls.Player.Move;
                _bindingIndex = 1;
                break;
            case KeyTypes.MoveDown:
                _action = Controls.Player.Move;
                _bindingIndex = 3;
                break;
            case KeyTypes.MoveLeft:
                _action = Controls.Player.Move;
                _bindingIndex = 2;
                break;
            case KeyTypes.MoveRight:
                _action = Controls.Player.Move;
                _bindingIndex = 4;
                break;
            case KeyTypes.Jump:
                _action = Controls.Player.Jump;
                break;
            case KeyTypes.Dash:
                _action = Controls.Player.Dash;
                break;
            case KeyTypes.Climb:
                _action = Controls.Player.Catch;
                break;
            case KeyTypes.Interact:
                _action = Controls.Player.Interaction;
                break;
        }

        LoadKeyBinding();
    }

    public new class UxmlTraits : VisualElement.UxmlTraits
    {
        private readonly UxmlStringAttributeDescription m_keyBinding = new UxmlStringAttributeDescription
            { name = "keyBinding" };

        private readonly UxmlEnumAttributeDescription<KeyTypes> m_keyType = new UxmlEnumAttributeDescription<KeyTypes>
            { name = "keyType", defaultValue = KeyTypes.MoveUp };

        public override IEnumerable<UxmlChildElementDescription> uxmlChildElementsDescription
        {
            get { yield break; }
        }

        public override void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc)
        {
            base.Init(ve, bag, cc);

            var keyBindingButton = (KeyBindingButton)ve;
            keyBindingButton.KeyBinding = m_keyBinding.GetValueFromBag(bag, cc);
            keyBindingButton.KeyType = m_keyType.GetValueFromBag(bag, cc);
        }
    }

    private void HandleKeyBindingButtonClicked()
    {
        if (_isListening)
        {
            _isListening = false;
            // OnKeyBindingCanceledEvent?.Invoke();
            _keyNameLabel.Focus();
            _rebindOperation?.Cancel();
        }
        else
        {
            _isListening = true;
            // OnKeyBindingChangedEvent?.Invoke();
            _keyBindingButton.Focus();

            if (Controls == null) return;
            StartListening();
        }
    }

    private void FocusOutEvent(FocusOutEvent evt)
    {
        if (_isListening)
        {
            _isListening = false;
            _rebindOperation?.Cancel();
            // OnKeyBindingCanceledEvent?.Invoke();
        }
    }

    public void OnKeyBindingChanged()
    {
        _keyNameLabel.Focus();
        ChangeKeyName();
    }

    public void OnKeyBindingCanceled()
    {
        _isListening = false;
        _keyNameLabel.Focus();
    }

    private void LoadKeyBinding()
    {
        if (Controls == null) return;

        if (File.Exists(SavePath))
        {
            var rebinds = File.ReadAllText(SavePath);
            Controls.Disable();
            Controls.LoadBindingOverridesFromJson(rebinds);
            Controls.Enable();
        }

        ChangeKeyName();
    }

    private void StartListening()
    {
        Controls.Disable();

        var index = _bindingIndex;
        if (index == 2)
        {
            index = 3;
        }
        else if (index == 3)
        {
            index = 2;
        }
        _rebindOperation = _action.PerformInteractiveRebinding(index)
            .WithControlsExcluding("<Pointer>/delta")
            .WithControlsExcluding("<Pointer>/position")
            .WithControlsExcluding("<Touchscreen>/touch*/position")
            .WithControlsExcluding("<Touchscreen>/touch*/delta")
            .WithControlsExcluding("<Mouse>/clickCount")
            .WithControlsExcluding("<Mouse>/leftButton")
            .WithControlsExcluding("<Mouse>/rightButton")
            .WithControlsExcluding("<Mouse>/middleButton")
            .WithControlsExcluding("<Mouse>/press")
            .WithCancelingThrough("<Keyboard>/escape")
            .OnMatchWaitForAnother(0.05f)
            .OnComplete(operation =>
            {
                var newBinding = operation.selectedControl.path;
                if (IsBindingInUse(newBinding))
                {
                    OnKeyBindingCanceled();
                }
                else
                {
                    OnKeyBindingChanged();
                    SaveKeyBinding();
                }

                operation.Dispose();
            })
            .OnCancel(operation =>
            {
                OnKeyBindingCanceled();
                operation.Dispose();
            });

        _rebindOperation.Start();

        Controls.Enable();
    }

    private bool IsBindingInUse(string newBinding)
    {
        foreach (var action in Controls.asset)
        {
            foreach (var binding in action.bindings)
            {
                if (binding.effectivePath == newBinding)
                {
                    return true;
                }
            }
        }

        return false;
    }

    private void SaveKeyBinding()
    {
        var rebinds = Controls.SaveBindingOverridesAsJson();
        File.WriteAllText(SavePath, rebinds);
    }

    public void ResetKeyBinding()
    {
        File.WriteAllText(SavePath, PreviousKey);
        LoadKeyBinding();
        ChangeKeyName();
    }

    private void ChangeKeyName()
    {
        var text = _action.GetBindingDisplayString().Split('/');
        var isMove =  _keyType is KeyTypes.MoveUp or KeyTypes.MoveDown or KeyTypes.MoveLeft or KeyTypes.MoveRight;
        _keyBindingButton.text = text[_bindingIndex - (isMove ? 1 : 0)];
    }
}

public enum KeyTypes
{
    MoveUp,
    MoveDown,
    MoveLeft,
    MoveRight,
    Jump,
    Dash,
    Climb,
    Interact
}