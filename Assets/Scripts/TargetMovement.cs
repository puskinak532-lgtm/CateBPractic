using UnityEngine;
public class TargetMovement : MonoBehaviour
{
    public RectTransform background;
    public float speed = 150f;
    Vector3 targetPosition;
    void Start()
    {
        SetNewPosition();
    }
    void Update()
    {
        MoveTarget();
        CheckPosition();
    }
    void MoveTarget()
    {
        transform.localPosition = Vector3.MoveTowards(
            transform.localPosition,
            targetPosition,
            speed * Time.deltaTime
        );
    }
    void CheckPosition()
    {
        if (Vector3.Distance(transform.localPosition, targetPosition) < 1f)
        {
            SetNewPosition();
        }
    }
    void SetNewPosition()
    {
        float halfWidth = background.rect.width / 2;
        float halfHeight = background.rect.height / 2;
        float x = Random.Range(-halfWidth, halfWidth);
        float y = Random.Range(-halfHeight, halfHeight);
        targetPosition = new Vector3(x, y, 0);
    }
}