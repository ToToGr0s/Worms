using UnityEngine;
using UnityEngine.InputSystem;

public class InputManagerGame : MonoBehaviour
{
    public Player player;
    // Pour les events faut dire merci à Olivier
    private void OnEnable()
    {
        Player.OnPlayerTurnStarted += SetPlayerInput;

    }

    private void OnDisable()
    {
        Player.OnPlayerTurnStarted -= SetPlayerInput;

    }

    private void SetPlayerInput(Player playerInput)
    {
        player = playerInput;
    }

    public void OnLook(InputAction.CallbackContext context)
    {

        player.OnLook(context);
    }

    public void OnMove(InputAction.CallbackContext context)
    {

        player.OnMove(context);
    }

    public void OnJump(InputAction.CallbackContext context)
    {

        player.OnJump(context);
    }

    public void OnFire(InputAction.CallbackContext context)
    {

        player.OnFire(context);
    }

    public void OnScroll(InputAction.CallbackContext context)
    {

        player.OnScroll(context);
    }

}
