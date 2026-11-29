using UnityEngine;

public class PortalAura : MonoBehaviour
{
    public ParticleSystem aura;
    public AudioSource sound;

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
}
