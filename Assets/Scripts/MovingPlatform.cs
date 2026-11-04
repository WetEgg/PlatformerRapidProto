using Unity.VisualScripting;
using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    [SerializeField] private Vector3 startPosition;
    [SerializeField] private Vector3 endPosition;
    private Vector3 moveToPosition;

    [SerializeField] private float moveTime = 1f;

    private float moveTimeCurrent = 0f;

    private void Start()
    {
        moveToPosition = startPosition;
    }

    void Update()
    {
        if(moveTimeCurrent >= moveTime)
        {
            if(moveToPosition == startPosition)
            {
                moveToPosition = endPosition;
            }
            else
            {
                moveToPosition = startPosition;
            }
        }

        transform.position = new Vector3(Mathf.Lerp(transform.position.x, moveToPosition.x, moveTime), Mathf.Lerp(transform.position.y, moveToPosition.y, moveTime), 0);
        moveTimeCurrent += Time.deltaTime;
    }
}
