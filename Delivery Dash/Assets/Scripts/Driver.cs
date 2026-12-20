using UnityEngine;
using UnityEngine.InputSystem;

public class Driver : MonoBehaviour
{
    [SerializeField] float steerSpeed = 0.5f;
    [SerializeField] float moveSpeed = 0.05f;

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current.upArrowKey.isPressed)
        {
            Debug.Log("Pressing forward");
        }

        else if (Keyboard.current.downArrowKey.isPressed)
        {
            Debug.Log("Pressing backward");
        }

        if (Keyboard.current.leftArrowKey.isPressed)
        {
            Debug.Log("Pressing left");
        }

        else if (Keyboard.current.rightArrowKey.isPressed)
        {
            Debug.Log("Pressing right");
        }

        transform.Rotate(0, 0, steerSpeed);
        transform.Translate(0, moveSpeed, 0);
    }
}