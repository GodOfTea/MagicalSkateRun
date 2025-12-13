using UnityEngine;

namespace __Game.Scripts.Magic
{
    public class EarthShield : DestructibleMagic
    {
        public SpriteRenderer Visual;
        public Collider2D Collider;
        
        public void Enable()
        {
            Visual.enabled = true;
            Collider.enabled = true;
        }
        
        public void Disable()
        {
            ForceDisable();
        }
        
        public void ForceDisable()
        {
            Visual.enabled = false;
            Collider.enabled = false;
        }

        public override void Destruct()
        {
            ForceDisable();
        }
    }
}