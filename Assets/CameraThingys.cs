using UnityEngine;

public class CameraThingys : MonoBehaviour
{

    public Transform target;
    public Vector3 offset = new Vector3(0, 20, -10);

    // Update is called once per frame
    void Update()
    {
        transform.position = target.position + offset;
    }
}
