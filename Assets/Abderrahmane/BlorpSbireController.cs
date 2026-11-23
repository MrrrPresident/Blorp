using UnityEngine;              
using UnityEngine.InputSystem;  

public class BlorpSbireController : MonoBehaviour   
{
    public InputAction transformerAction;  
    private Animator blorpAnim;            

    void Start()  
    {
        blorpAnim = GetComponent<Animator>();  
        transformerAction.Enable();            
    }

    void Update()  
    {
        if (transformerAction.triggered)        
        {
            blorpAnim.SetTrigger("Transformer");  
        }
    }
}
