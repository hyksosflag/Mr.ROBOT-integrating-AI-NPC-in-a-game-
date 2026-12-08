using UnityEngine;

public class HingeAnchorLinker : MonoBehaviour
{
    public Transform childAnchorPoint; 

    private HingeJoint hingeJoint;

    void Start()
    {
        hingeJoint = GetComponent<HingeJoint>();

        if (hingeJoint != null && childAnchorPoint != null)
        {
            // Calculate the child's position relative to the parent's position in local space
            Vector3 localAnchor = transform.InverseTransformPoint(childAnchorPoint.position);

            // Assign the local position to the Hinge Joint's anchor property
            hingeJoint.anchor = localAnchor;

            Debug.Log($"Hinge Joint anchor set to: {localAnchor.ToString()}");
        }
        else
        {
            Debug.LogError("HingeJoint component or childAnchorPoint reference not found!");
        }
    }
}
