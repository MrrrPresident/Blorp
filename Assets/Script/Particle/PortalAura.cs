using UnityEngine;

public class PortalAura : MonoBehaviour
{
    public ParticleSystem aura;

    void OnBecameVisible()
    {
        aura.Play();
    }

    void OnBecameInvisible()
    {
        aura.Stop(); 
    }
}
