using Unity.VisualScripting;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private Vector3[] patrolPoints;
    [SerializeField] private float movementSpeed;

    private int patrolPointCurrent = 0;

    void Update()
    {
        transform.position = Vector2.MoveTowards(transform.position, patrolPoints[patrolPointCurrent], movementSpeed * Time.deltaTime);

        if(transform.position == patrolPoints[patrolPointCurrent])
        {
            if(patrolPoints.Length - 1 == patrolPointCurrent)
            {
                patrolPointCurrent -= 1;
            }
            else
            {
                patrolPointCurrent += 1;
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Player") && collision.transform.position.y > gameObject.transform.position.y)
        {
            Rigidbody2D rb = collision.GetComponent<Rigidbody2D>(); 
            rb.linearVelocityY = collision.GetComponent<PlayerController>().jumpSpeed;

            Health health = GetComponent<Health>();
            health.TakeDamage(1);
        }
    }
}
