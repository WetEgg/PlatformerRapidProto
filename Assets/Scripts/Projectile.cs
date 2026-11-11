using UnityEngine;
using UnityEngine.EventSystems;

public class Projectile : MonoBehaviour
{
    [SerializeField] private float projectileSpeed = 5f;
    [SerializeField] private int projectileDamage = 1;
    [SerializeField] private float projectileLifetimeMax = 3f;

    public Vector3 targetPosition;
    private Vector3 moveDirection;

    private float projectileLifetimeCurrent = 0;

    private void Start()
    {
        moveDirection = (targetPosition - transform.position);
        moveDirection = Vector3.Normalize(moveDirection);
    }

    private void Update()
    {
        if(projectileLifetimeCurrent < projectileLifetimeMax)
        {
            projectileLifetimeCurrent += Time.deltaTime;
        }
        else
        {
            Destroy(gameObject);
        }

        transform.position += (moveDirection * projectileSpeed) * Time.deltaTime;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Player"))
        {
            Health health = collision.GetComponent<Health>();
            health.TakeDamage(projectileDamage);
        }
    }
}
