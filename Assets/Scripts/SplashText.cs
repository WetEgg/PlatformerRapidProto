using UnityEngine;

public class SplashText : MonoBehaviour
{
    private Vector3 currentScale;
    private Vector3 targetScale;

    [SerializeField] private float bounceScale;
    [SerializeField] private float bounceScaleTime = 2f;
    private float bounceScaleTimeCurrent = 0f;

    private void Start()
    {
        currentScale = transform.localScale;
        targetScale = transform.localScale * bounceScale;
    }

    void Update()
    {
        if(bounceScaleTimeCurrent >= bounceScaleTime)
        {
            Vector3 tempScale = currentScale;
            currentScale = targetScale;
            targetScale = tempScale;

            bounceScaleTimeCurrent = 0;
        }

        bounceScaleTimeCurrent += Time.deltaTime;

        float currentLerp = (1 / bounceScaleTime) * bounceScaleTimeCurrent;
        transform.localScale = new Vector3(Mathf.Lerp(currentScale.x, targetScale.x, currentLerp), Mathf.Lerp(currentScale.y, targetScale.y, currentLerp), 1);
    }
}
