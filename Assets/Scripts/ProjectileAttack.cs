using System.Security.Cryptography;
using UnityEngine;

public class ProjectileAttack : MonoBehaviour
{
    [SerializeField] private GameObject projectilePrefab;

    [SerializeField] private float projectileAttackInterval = 2f;
    private float projectileAttackCooldown = 0f;

    GameObject player;
    CircleCollider2D circleCollider2D;

    private void Awake()
    {
        circleCollider2D = gameObject.GetComponent<CircleCollider2D>();
    }

    private void Update()
    {
        if(projectileAttackCooldown > 0)
        {
            projectileAttackCooldown -= Time.deltaTime;
        }
        else if(player != null && Vector3.Distance(player.transform.position, transform.position) > circleCollider2D.radius * 0.4) //Don't fire projectile if the player is too close to enemy, avoids unfair projectile hits when jumping on enemy
        {
            FireProjectile();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Player"))
        {
            player = collision.gameObject;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            player = null;
        }
    }

    private void FireProjectile()
    {
        projectileAttackCooldown = projectileAttackInterval;

        GameObject projectileSpawned = Instantiate(projectilePrefab, transform.position, transform.rotation);
        Projectile projectile = projectileSpawned.GetComponent<Projectile>();
        projectile.targetPosition = player.transform.position;
    }
}
