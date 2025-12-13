using __Game.Scripts.Magic;
using UnityEngine;

public abstract class DestructibleObstacle : Obstacle
{
    protected override void OnTriggerEnter2D(Collider2D other)
    {
        base.OnTriggerEnter2D(other);
        
        if (other.TryGetComponent(out DestructibleMagic destructibleMagic))
        {
            if (destructibleMagic.MagicType == ObstacleType)
            {
                destructibleMagic.Destruct();
                Hide();
            }
        }
    }
}