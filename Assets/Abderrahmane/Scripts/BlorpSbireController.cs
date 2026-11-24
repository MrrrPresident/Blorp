using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class BlorpSbireController : MonoBehaviour
{
    public InputAction petitSlashAction;
    public InputAction grosSlashAction;
    public ParticleSystem effetLiquefaction;
    public AudioClip sonLiquefaction;
    public Slider barreDeVie;
    private Animator blorpAnim;
    private AudioSource blorpAudio;
    private PointsDeVie vie;
    private bool estTransforme = false;

    void Start()
    {
        blorpAnim = GetComponent<Animator>();
        blorpAudio = GetComponent<AudioSource>();
        petitSlashAction.Enable();
        grosSlashAction.Enable();
        vie = new PointsDeVie(28);
        barreDeVie.maxValue = vie.ObtenirVieMax();
        barreDeVie.value = vie.ObtenirVie();
    }

    void Update()


    {

        if (petitSlashAction.triggered)
        {
            RecevoirAttaque(Random.Range(4, 6));
        }
        if (grosSlashAction.triggered)
        {
            RecevoirAttaque(Random.Range(10, 13));
        }
    }

    public void RecevoirAttaque(int degats)
    {
        vie.RecevoirDegats(degats);
        barreDeVie.value = vie.ObtenirVie();

        if (vie.EstMort())
        {
            barreDeVie.fillRect.gameObject.SetActive(false);
        }

        Debug.Log("Slime : " + vie.ObtenirVie() + " PV");

        if (vie.EstMort())
        {
            Destroy(gameObject);
        }
        else if (vie.EstAMoitie() && !estTransforme)
        {
            estTransforme = true;
            blorpAnim.SetTrigger("Transformer");
            effetLiquefaction.Play();
            blorpAudio.PlayOneShot(sonLiquefaction, 1.0f);
        }
    }
}