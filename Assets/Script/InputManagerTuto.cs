using UnityEngine;
using UnityEngine.InputSystem;

public class InputManagerTuto : MonoBehaviour
{
    public PlayerTuto playertuto;
    public TurnManager turnManager;

    public void OnLook(InputAction.CallbackContext context)
    {

        playertuto.OnLook(context);
    }

    public void OnMove(InputAction.CallbackContext context)
    {

        playertuto.OnMove(context);
    }

    public void OnJump(InputAction.CallbackContext context)
    {

        playertuto.OnJump(context);
    }

    public void OnFire(InputAction.CallbackContext context)
    {

        playertuto.OnFire(context);
    }

    public void OnScroll(InputAction.CallbackContext context)
    {

        playertuto.OnScroll(context);
    }


}
