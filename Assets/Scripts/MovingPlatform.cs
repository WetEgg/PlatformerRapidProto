using Unity.VisualScripting;
using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    [SerializeField] private GameObject startPointCube;
    [SerializeField] private GameObject endPointCube;

    [SerializeField] private float moveTime = 1f;

    [SerializeField] private Rigidbody2D rigidbody;

    private float moveTimeCurrent = 0f;

    private void Start()
    {
        transform.position = startPointCube.transform.position;
    }

    void FixedUpdate()
    {
        if(moveTimeCurrent >= moveTime)
        {
            GameObject tempCube = startPointCube;
            startPointCube = endPointCube;
            endPointCube = tempCube;

            moveTimeCurrent = 0;
        }

        float currentLerp = (1 / moveTime) * moveTimeCurrent;

        rigidbody.MovePosition(new Vector3(Mathf.Lerp(startPointCube.transform.position.x, endPointCube.transform.position.x, currentLerp), Mathf.Lerp(startPointCube.transform.position.y, endPointCube.transform.position.y, currentLerp), 0));
        moveTimeCurrent += Time.deltaTime;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.CompareTag("Player"))
        {
            collision.gameObject.transform.parent = transform;
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            collision.gameObject.transform.parent = null;
        }
    }
}
