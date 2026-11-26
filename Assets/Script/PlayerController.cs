using UnityEngine;
using UnityEngine.InputSystem;

//Déplacement vue de dessus en 4 directions (même style que le Prototype 2).
public class PlayerController : MonoBehaviour
{
    public InputAction moveAction;
    public Vector2 moveInput;
    public float speed = 5.0f; //en cases par seconde (1 case = 1 unité)
    private Animator herosAnim;
    private string direction = "Bas";

    void Start()
    {
        moveAction.Enable();
        herosAnim = GetComponent<Animator>();
    }

    void Update()
    {
        moveInput = moveAction.ReadValue<Vector2>();
        transform.Translate(Vector2.right * moveInput.x * Time.deltaTime * speed);
        transform.Translate(Vector2.up * moveInput.y * Time.deltaTime * speed);

        if (moveInput.y < 0) 
        {
            direction = "Bas"; herosAnim.Play("Heros_MarcheBas"); 
        }
        else if (moveInput.y > 0) 
        {
            direction = "Haut"; herosAnim.Play("Heros_MarcheHaut"); 
        }
        else if (moveInput.x < 0) 
        { 
            direction = "Gauche"; herosAnim.Play("Heros_MarcheGauche"); 
        }
        else if (moveInput.x > 0) {
            direction = "Droite"; herosAnim.Play("Heros_MarcheDroite"); 
        }
        else 
        { 
            herosAnim.Play("Heros_Repos" + direction); 
        }
    }
}