using UnityEngine;

public class EarthObstacle : DestructibleObstacle
{
    [SerializeField] private SpriteRenderer _visual;

    public override void Hide()
    {
        _visual.enabled = false;
    }
}