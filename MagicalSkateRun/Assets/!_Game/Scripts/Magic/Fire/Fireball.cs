using UnityEngine;

namespace __Game.Scripts.Magic
{
    public class Fireball : DestructibleMagic
    {
        private Rigidbody2D rb;

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
        }

        public void Initialize(float speed, Vector2 direction)
        {
            rb.linearVelocity = direction * speed;
            Destroy(gameObject, 5f);
        }

        public override void Destruct()
        {
            Destroy(gameObject);
        }
    }
}