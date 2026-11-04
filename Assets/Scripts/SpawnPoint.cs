using UnityEngine;

public class SpawnPoint : MonoBehaviour
{
    [SerializeField] public int spawnPointNumber = 0;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("player"))
        {
            GameStateHandler gameStateHandler = other.GetComponent<GameStateHandler>();

            if(gameStateHandler.getSpawnPointNumber() < spawnPointNumber)
            {
                gameStateHandler.setSpawnPoint(this);
            }
        }
    }
}