using UnityEngine;
using UnityEngine.InputSystem;

public class InventoryWeapon : MonoBehaviour
{
    [Header("Weapon Settings")]
    [SerializeField] private GameObject[] weapons;
    [SerializeField] private int startingWeaponIndex = 0;

    private int currentWeaponIndex = 0;
    private Weapon currentWeapon;
    private Player player;

    void Start()
    {
        player = GetComponent<Player>();

        if (player == null)
        {
            Debug.LogError("Player script not found on " + gameObject.name);
            return;
        }

        if (weapons == null || weapons.Length == 0)
        {
            Debug.LogError("No weapons assigned in WeaponManager!");
            return;
        }

        for (int i = 0; i < weapons.Length; i++)
        {
            weapons[i].SetActive(false);
        }

        SwitchWeapon(startingWeaponIndex);
    }


    public void SwitchWeapon(int weaponIndex)
    {
        if (weaponIndex < 0 || weaponIndex >= weapons.Length) return;

        if (currentWeapon != null)
        {
            currentWeapon.SetTrajectoryVisible(false);
        }

        for (int i = 0; i < weapons.Length; i++)
        {
            weapons[i].SetActive(false);
        }

        weapons[weaponIndex].SetActive(true);
        currentWeaponIndex = weaponIndex;

        currentWeapon = weapons[weaponIndex].GetComponent<Weapon>();
        player.currentWeapon = currentWeapon;

        Debug.Log("Weapon switched to: " + weapons[weaponIndex].name);
        Debug.Log("Current weapon is null? " + (player.currentWeapon == null));
    }


    public void OnWeapon1(InputAction.CallbackContext context)
    {
        if (!context.performed) return;
        if (player == null) return;
        if (!player.CanAct) return;
        SwitchWeapon(0);
    }

    public void OnWeapon2(InputAction.CallbackContext context)
    {
        if (!context.performed) return;
        if (player == null) return;
        if (!player.CanAct) return;
        SwitchWeapon(1);
    }

    public void OnWeapon3(InputAction.CallbackContext context)
    {
        if (!context.performed) return;
        if (player == null) return;
        if (!player.CanAct) return;
        SwitchWeapon(2);
    }

    public void OnWeapon4(InputAction.CallbackContext context)
    {
        if (!context.performed) return;
        if (player == null) return;
        if (!player.CanAct) return;
        SwitchWeapon(3);
    }


    public Weapon GetCurrentWeapon()
    {
        return currentWeapon;
    }
}
