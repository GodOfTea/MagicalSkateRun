using __Game.Scripts.Magic;
using UnityEngine;

namespace Magic.Water
{
    /* Jump */
    public class WaterMagic : BaseMagic
    {
        public Player Player;
        public float JumpPower = 10f;
        
        public override void Perform()
        {
            base.Perform();
            
            /* todo: добавить макс. высоту после которой спуск вниз, нужен ли модификатор (скорее всего да, но не точно) */
            Player.Rb.linearVelocity = new Vector2(Player.Rb.linearVelocity.x, JumpPower);
            SetOnCooldown();
        }
    }
}