using UnityEngine;

public class TimedPlatform : MonoBehaviour
{
    [SerializeField] private GameObject platformVisuals;
    [SerializeField] private BoxCollider2D boxCollider2D;

    [SerializeField] private float platformLifetime = 1f;
    private float platformLifetimeCurrent = 0f;
    private bool platformDecaying = false;

    [SerializeField] private bool platformRespawns = true;
    [SerializeField] private float platformRespawnTime = 2f;
    private float platformRespawnTimeCurrent = 0f;
    private bool platformRespawning = false;

    private void Update()
    {
        if(platformLifetimeCurrent > 0)
        {
            platformLifetimeCurrent -= Time.deltaTime;
            SetVisiblity(true, (1 / platformLifetime) * platformLifetimeCurrent);
        }
        else if(platformDecaying)
        {
            if(!platformRespawns)
            {
                Destroy(gameObject);
            }

            SetVisiblity(false, 1);
            boxCollider2D.enabled = false;

            platformRespawning = true;
            platformRespawnTimeCurrent = platformRespawnTime;

            platformDecaying = false;

            print("Platform decayed");
        }

        if(platformRespawning)
        {
            if(platformRespawnTimeCurrent > 0)
            {
                platformRespawnTimeCurrent -= Time.deltaTime;
            }
            else
            {
                SetVisiblity(true, 1);
                boxCollider2D.enabled = true;

                platformRespawning = false;

                print("Platform respawned");
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Player") && !platformDecaying && !platformRespawning)
        {
            platformDecaying = true;
            platformLifetimeCurrent = platformLifetime;
        }
    }

    private void SetVisiblity(bool visibility, float alpha)
    {
        foreach(Transform child in transform.GetChild(0))
        {
            child.GetComponent<SpriteRenderer>().enabled = visibility;
            Color color = child.GetComponent<SpriteRenderer>().color;
            color.a = alpha;
            child.GetComponent<SpriteRenderer>().color = color;
        }
    }
}