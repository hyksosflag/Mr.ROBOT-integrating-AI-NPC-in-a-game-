using UnityEngine;

public class MovingObs : MonoBehaviour
{
    public float speed = 3f;
    public float distance = 5f;

    private Vector3 startPosition;
    private bool movingLeft = true;

    private void Start()
    {
        startPosition = transform.position;
    }

    private void Update()
    {
        if (movingLeft)
        {
            transform.Translate(Vector3.left * speed * Time.deltaTime);

            if (transform.position.x <= startPosition.x - distance)
            {
                movingLeft = false;
            }
        }
        else
        {
            transform.Translate(Vector3.right * speed * Time.deltaTime);

            if (transform.position.x >= startPosition.x + distance)
            {
                movingLeft = true;
            }
        }
    }
}
