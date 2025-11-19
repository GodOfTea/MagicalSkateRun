using UnityEngine;

public class Ground : MonoBehaviour
{
    public Transform GroundMovePart;
    public GroundSpawner GroundSpawner;

    public void Move(float speed)
    {
        GroundMovePart.position += Vector3.left * (speed * Time.deltaTime);
    }
}