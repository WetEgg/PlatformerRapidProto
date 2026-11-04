using UnityEngine;

public class SpawnPoint : MonoBehaviour
{
    [SerializeField] public int spawnPointNumber = 0;


    private void OnTriggerEnter2D(Collider2D collision)
    {
        print("comparing tag");

        if (collision.CompareTag("Player"))
        {
            GameStateHandler gameStateHandler = collision.GetComponent<GameStateHandler>();

            print("getting state handler");

            if (gameStateHandler.getSpawnPointNumber() < spawnPointNumber)
            {
                gameStateHandler.setSpawnPoint(this);
                print("updated spawn point");
            }
        }
    }
}