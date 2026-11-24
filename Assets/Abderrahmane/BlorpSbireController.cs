using UnityEngine;              
using UnityEngine.InputSystem;  

public class BlorpSbireController : MonoBehaviour   
{
    public InputAction transformerAction;
    public ParticleSystem effetLiquefaction;
    public AudioClip sonLiquefaction;
    private Animator blorpAnim;
    private AudioSource blorpAudio;

    void Start()  
    {
        blorpAnim = GetComponent<Animator>();
        blorpAudio = GetComponent<AudioSource>();
        transformerAction.Enable();            
    }

    void Update()  
    {
        if (transformerAction.triggered)        
        {
            blorpAnim.SetTrigger("Transformer");
            effetLiquefaction.Play();
            blorpAudio.PlayOneShot(sonLiquefaction, 1.0f);
        }
    }
}
