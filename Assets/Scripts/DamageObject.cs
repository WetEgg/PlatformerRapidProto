using UnityEngine;

public class DamageObject : MonoBehaviour
{
    [SerializeField] int damage;

    [SerializeField] float bounceVelocityX = 0f;
    [SerializeField] float bounceVelocityY = 1f;

    [SerializeField] bool goToCheckpointOnDamage = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Player"))
        {
            Health health = collision.GetComponent<Health>();
            health.TakeDamage(damage);

            if(goToCheckpointOnDamage)
            {

            }
            else
            {
                Rigidbody2D rb = collision.GetComponent<Rigidbody2D>();
                rb.linearVelocityX = bounceVelocityX;
                rb.linearVelocityY = bounceVelocityY;
            }
        }
    }
}
