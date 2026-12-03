using Unity.VisualScripting;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private Vector3[] patrolPoints;
    [SerializeField] private float movementSpeed;

    [SerializeField] private int scoreValue = 100;

    private int patrolPointCurrent = 0;
    private bool reverseDirection = false;

    void Update()
    {
        if(patrolPoints.Length == 0)
        {
            return;
        }

        transform.position = Vector2.MoveTowards(transform.position, patrolPoints[patrolPointCurrent], movementSpeed * Time.deltaTime);

        if(transform.position == patrolPoints[patrolPointCurrent])
        {
            if((patrolPoints.Length - 1 == patrolPointCurrent && !reverseDirection) || (0 == patrolPointCurrent && reverseDirection))
            {
                reverseDirection = reverseDirection ? false : true;
            }
            else
            {
                if(reverseDirection)
                {
                    patrolPointCurrent -= 1;
                }
                else
                {
                    patrolPointCurrent += 1;
                }
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Player") && collision.transform.position.y - 1 > gameObject.transform.position.y)
        {
            Rigidbody2D rb = collision.GetComponent<Rigidbody2D>(); 
            rb.linearVelocityY = collision.GetComponent<PlayerController>().jumpSpeed;

            GameStateHandler gameStateHandler = collision.GetComponent<GameStateHandler>();
            gameStateHandler.UpdateScore(scoreValue);

            Health health = GetComponent<Health>();
            health.TakeDamage(1);
        }
    }
}
