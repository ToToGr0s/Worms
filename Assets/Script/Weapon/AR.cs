using UnityEngine;

public class AR : Weapon
{
    public override string WeaponName => "Ar";

    public override void Shoot()
    {
        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
        Projectile projectile = bullet.GetComponent<Projectile>();
        projectile.SetShooter(GetComponentInParent<Player>());
        projectile.Launch(firePoint.position, firePoint.forward * currentForce);
        Debug.Log("Tir fait");
    }
}
