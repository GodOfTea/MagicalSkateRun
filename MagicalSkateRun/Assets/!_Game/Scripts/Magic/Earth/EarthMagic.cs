using System.Collections;
using UnityEngine;

namespace __Game.Scripts.Magic
{
    public class EarthMagic : BaseMagic
    {
        public float ShieldDuration = 0.5f;
        public EarthShield Shield;

        public override void Init()
        {
            Shield.ForceDisable();
        }

        public override void Perform()
        {
            base.Perform();
            
            Shield.Enable();
            StartCoroutine(DisableShieldAfterDuration());
            SetOnCooldown();
        }
        
        private IEnumerator DisableShieldAfterDuration()
        {
            yield return new WaitForSeconds(ShieldDuration);
            Shield.Disable();
        }
    }
}