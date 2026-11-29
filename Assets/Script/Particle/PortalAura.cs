using UnityEngine;

public class PortalAura : MonoBehaviour
{
    public ParticleSystem aura;
    public AudioSource sound;
    public Animator animator;

    void OnBecameVisible()
    {
        aura.Play();
        sound.PlayDelayed(0.5f);
    }

    void OnBecameInvisible()
    {
        aura.Stop();
        sound.Stop();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
            animator.SetBool("PlayerNear", true);
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
            animator.SetBool("PlayerNear", false);
    }
}
