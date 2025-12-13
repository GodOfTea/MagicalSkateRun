using System.Collections;
using __Game.Scripts.Gameplay;
using UnityEngine;

namespace __Game.Scripts.Magic
{
    /* Dash */
    public class AirMagic : BaseMagic
    {
        public float DashDuration = 0.2f;
        
        public override void Perform()
        {
            base.Perform();

            StartCoroutine(DoDash());
            SetOnCooldown();
        }

        private IEnumerator DoDash()
        {
            GameSpeed.GS.MoveModifier = 2f;
            yield return new WaitForSeconds(DashDuration);
            GameSpeed.GS.MoveModifier = 1f;
        }
    }
}