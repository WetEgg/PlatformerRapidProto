using UnityEngine;

public class SpawnPoint : MonoBehaviour
{
    [SerializeField] public int spawnPointNumber = 0;
    [SerializeField] private bool final = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            GameStateHandler gameStateHandler = collision.GetComponent<GameStateHandler>();

            if (final)
            {
                gameStateHandler.EndLevel();
            }

            if (gameStateHandler.getSpawnPointNumber() < spawnPointNumber)
            {
                gameStateHandler.setSpawnPoint(this);
            }
        }
    }
}