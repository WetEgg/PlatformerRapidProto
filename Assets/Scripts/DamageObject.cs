using UnityEngine;

public class DamageObject : MonoBehaviour
{
    [SerializeField] int damage = 1;
    [SerializeField] float bounceForce = 5f;

    [SerializeField] bool goToCheckpointOnDamage = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Player"))
        {
            Health health = collision.GetComponent<Health>();
            health.TakeDamage(damage);

            if (goToCheckpointOnDamage)
            {
                GameStateHandler gameStateHandler = collision.GetComponent<GameStateHandler>();
                gameStateHandler.spawnAtSpawnPoint();
            }
            else
            {
                Rigidbody2D rb = collision.GetComponent<Rigidbody2D>();

                Vector2 bounceDirection = new Vector2(collision.transform.position.x - transform.position.x, collision.transform.position.y - transform.position.y);
                bounceDirection = Vector2.Normalize(bounceDirection) * bounceForce;

                rb.linearVelocityX = bounceDirection.x;
                rb.linearVelocityY = bounceDirection.y;

                if (rb.linearVelocityY < 2.5)
                {
                    rb.linearVelocityY = 2.5f; //Add some extra upwards force to bounce back for head on collisions
                }
            }
        }
    }
}
