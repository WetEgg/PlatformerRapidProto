using UnityEngine;

public class JumpPad : MonoBehaviour
{
    [SerializeField] private float jumpForce = 15f;
    [SerializeField] private bool bounceDirectlyUp = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Player"))
        {
            Rigidbody2D rb = collision.GetComponent<Rigidbody2D>();

            if (bounceDirectlyUp)
            {
                rb.linearVelocityY = jumpForce;
            }
            else
            {
                Vector2 bounceDirection = new Vector2(collision.transform.position.x - transform.position.x, collision.transform.position.y - transform.position.y);
                bounceDirection = Vector2.Normalize(bounceDirection) * jumpForce;

                rb.linearVelocityX = bounceDirection.x;
                rb.linearVelocityY = bounceDirection.y;
            }
        }
    }
}
