using UnityEngine;

public class AR_Tuto : Weapon_Tuto
{
    public override string WeaponName => "Sniper";

    public override void Shoot()
    {
        if (FlashPrefab)
        {
            GameObject flash = Instantiate(FlashPrefab, firePoint.position, firePoint.rotation);
            Destroy(flash, 0.05f);
        }
        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
        bullet.GetComponent<Projectile>().Launch(firePoint.position, firePoint.forward * currentForce);
    }
}
