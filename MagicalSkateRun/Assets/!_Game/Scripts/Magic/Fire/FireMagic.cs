using UnityEngine;

namespace __Game.Scripts.Magic
{
    public class FireMagic : BaseMagic
    {
        public Fireball FireballPrefab;
        [SerializeField] private Transform firePoint;
        [SerializeField] private float fireballSpeed = 10f;

        public override void Perform()
        {
            base.Perform();
            
            Fireball fireball = Instantiate(FireballPrefab, firePoint.position, firePoint.rotation);
            fireball.Initialize(fireballSpeed, firePoint.right);
            SetOnCooldown();
        }
    }
}