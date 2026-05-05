using System;
using UnityEngine;
using UnityEngine.InputSystem;

using static PlayerInputActions;

[CreateAssetMenu(fileName = "InputReader", menuName = "Scriptable Objects/InputReader")]
public class InputReader : ScriptableObject, IPlayerActions, IUIActions
{
    public event Action<Vector2> MoveEvent;


    private PlayerInputActions playerInputActions;

    private void OnEnable()
    {
        if (playerInputActions == null)
        {
            playerInputActions = new PlayerInputActions();
            playerInputActions.Player.SetCallbacks(this);
            playerInputActions.UI.SetCallbacks(this);
        }


        playerInputActions.Player.Enable();

    }

    private void OnDisable()
    {
        playerInputActions.Player.SetCallbacks(null);
        playerInputActions.Disable();
    }
    public void OnCancel(InputAction.CallbackContext context)
    {
        //noop
    }

    public void OnClick(InputAction.CallbackContext context)
    {
        //noop
    }

    public void OnFire(InputAction.CallbackContext context)
    {
        //noop
    }

    public void OnLook(InputAction.CallbackContext context)
    {
        //noop
    }

    public void OnMiddleClick(InputAction.CallbackContext context)
    {
        //noop
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        Debug.Log("Moving");
        if (context.phase == InputActionPhase.Performed) {
            Debug.Log("Moving");
            MoveEvent?.Invoke(context.ReadValue<Vector2>());
        }
        
    }

    public void OnNavigate(InputAction.CallbackContext context)
    {
        //noop
    }

    public void OnPoint(InputAction.CallbackContext context)
    {
        //noop
    }

    public void OnRightClick(InputAction.CallbackContext context)
    {
        //noop
    }

    public void OnScrollWheel(InputAction.CallbackContext context)
    {
        //noop
    }

    public void OnSubmit(InputAction.CallbackContext context)
    {
        //noop
    }

    public void OnTrackedDeviceOrientation(InputAction.CallbackContext context)
    {
        //noop
    }

    public void OnTrackedDevicePosition(InputAction.CallbackContext context)
    {
        //noop
    }

    public void OnAttack(InputAction.CallbackContext context)
    {
        throw new NotImplementedException();
    }

    public void OnInteract(InputAction.CallbackContext context)
    {
        throw new NotImplementedException();
    }

    public void OnCrouch(InputAction.CallbackContext context)
    {
        throw new NotImplementedException();
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        throw new NotImplementedException();
    }

    public void OnPrevious(InputAction.CallbackContext context)
    {
        throw new NotImplementedException();
    }

    public void OnNext(InputAction.CallbackContext context)
    {
        throw new NotImplementedException();
    }

    public void OnSprint(InputAction.CallbackContext context)
    {
        throw new NotImplementedException();
    }

    public void OnFuckGod(InputAction.CallbackContext context)
    {
        Debug.Log($"I Am a gamedev failure");
    }
}
