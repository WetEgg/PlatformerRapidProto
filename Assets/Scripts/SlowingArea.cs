using UnityEngine;

public class SlowingArea : MonoBehaviour
{
    private float originalMoveSpeed = 0f;
    [SerializeField] private float slowedSpeedMultiplier = 0.5f;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Player"))
        {
            PlayerController playerController = collision.GetComponent<PlayerController>();

            if(originalMoveSpeed == 0f)
            {
                originalMoveSpeed = playerController.moveSpeed;
            }

            playerController.moveSpeed *= slowedSpeedMultiplier;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if(collision.CompareTag("Player"))
        {
            PlayerController playerController = collision.GetComponent<PlayerController>();
            playerController.moveSpeed = originalMoveSpeed;
        }
    }
}
