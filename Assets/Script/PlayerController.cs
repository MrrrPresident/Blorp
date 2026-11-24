using UnityEngine;
using UnityEngine.InputSystem;

//Déplacement vue de dessus en 4 directions (même style que le Prototype 2).
public class PlayerController : MonoBehaviour
{
    public InputAction moveAction;
    public Vector2 moveInput;
    public float speed = 5.0f; //en cases par seconde (1 case = 1 unité)

    void Start()
    {
        moveAction.Enable();
    }

    void Update()
    {
        moveInput = moveAction.ReadValue<Vector2>();
        transform.Translate(Vector2.right * moveInput.x * Time.deltaTime * speed);
        transform.Translate(Vector2.up * moveInput.y * Time.deltaTime * speed);
    }
}