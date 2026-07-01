using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public float speed = 5;

    void Update()
    {
        Vector2 movement2d = InputSystem.actions["Move"].ReadValue<Vector2>();
        Vector3 movement = new Vector3(movement2d.x, 0, movement2d.y);

        transform.Translate(movement * speed * Time.deltaTime, Space.World);
    }
}
