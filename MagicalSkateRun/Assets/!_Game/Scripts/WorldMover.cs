using UnityEngine;

public class WorldMover : MonoBehaviour
{
    public float StartingGameSpeed = 5f;
    public float GameSpeed = 5f;
    public float GameSpeedIncreaseRate = 0.1f;
    
    public Ground Ground;

    private void Start()
    {
        NewGame();
    }

    private void Update()
    {
        GameSpeed += GameSpeedIncreaseRate * Time.deltaTime;
        Ground.Move(GameSpeed);
    }

    private void NewGame()
    {
        GameSpeed = StartingGameSpeed;
    }
}
