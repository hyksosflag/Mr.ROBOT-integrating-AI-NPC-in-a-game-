using UnityEngine;

public class Rotator : MonoBehaviour
{

 // Update is called once per frame
 void Update()
    {
 // Rotate the object on X, Y, and Z axes by specified amounts, adjusted for frame rate.
        transform.Rotate (new Vector3 (60, 0, 0) * Time.deltaTime);
    }
 
}
