using UnityEngine;
using UnityEngine.Tilemaps;

public class ParallaxController : MonoBehaviour
{
    private float length, startpos;
    private GameObject playerCamera;
    public float parallaxEffect;

    void Start()
    {
        playerCamera = GameObject.Find("Main Camera");

        startpos = transform.position.x;
        length = GetComponent<TilemapRenderer>().bounds.size.x;
    }

    void Update()
    {
        float temp = (playerCamera.transform.position.x * (1 - parallaxEffect));
        float dist = (playerCamera.transform.position.x * parallaxEffect);

        transform.position = new Vector3(startpos + dist, transform.position.y, transform.position.z);

        if (temp > startpos + length)
        {
            startpos += length;
        }
        else if (temp < startpos - length)
        {
            startpos -= length;
        }
    }
}