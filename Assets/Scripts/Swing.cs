using UnityEngine;

public class Swing : MonoBehaviour
{
    Rigidbody rb;
    public float moveSpeed;
    public float leftAngle;
    public float rightAngle;

    bool movingClockwise;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        Debug.Log(transform.rotation.x);

        Move();
    }

    public void ChangeMoveDirection()
    {
        if(transform.rotation.x > rightAngle)
        {
            movingClockwise = false;
        }

        if(transform.rotation.x < leftAngle)
        {
            movingClockwise = true;
        }
    }

    public void Move()
    {
        ChangeMoveDirection();

        if (movingClockwise)
        {
            rb.angularVelocity = new Vector3(moveSpeed, 0, 0);
        }
        if (!movingClockwise)
        {
            rb.angularVelocity = new Vector3(-moveSpeed, 0, 0);
        }
    }
}
