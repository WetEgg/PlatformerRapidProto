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
        moveDirection = Vector3.Normalize(targetPosition - transform.position);
    }

    private void Update()
    {
        if (projectileLifetimeCurrent < projectileLifetimeMax)
        {
            projectileLifetimeCurrent += Time.deltaTime;
        }
        else
        {
            Destroy(gameObject);
        }

        transform.position += (moveDirection * projectileSpeed) * Time.deltaTime;
        Debug.DrawRay(transform.position, moveDirection, Color.red, 20f);

        if (Physics2D.Raycast(transform.position, moveDirection, 0.1f, LayerMask.GetMask("Default")))
        {
            Destroy(gameObject);
        }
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
