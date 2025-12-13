using UnityEngine;

namespace __Game.Scripts.Magic
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class DestructibleMagic : MonoBehaviour
    {
        public MagicType MagicType;

        public virtual void Destruct() { }
    }
}