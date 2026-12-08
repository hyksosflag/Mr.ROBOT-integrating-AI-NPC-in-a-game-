using UnityEngine;

public class MovingObstacle : MonoBehaviour
{
    public float speed = 3f;
    public float distance = 5f;

    private Vector3 startPosition;
    private bool movingForward = true;

    private void Start()
    {
        startPosition = transform.position;
    }

    private void Update()
    {
        if (movingForward)
        {
            transform.Translate(Vector3.forward * speed * Time.deltaTime);

            if (transform.position.z >= startPosition.z + distance)
            {
                movingForward = false;
            }
        }
        else
        {
            transform.Translate(Vector3.back * speed * Time.deltaTime);

            if (transform.position.z <= startPosition.z - distance)
            {
                movingForward = true;
            }
        }
    }
}