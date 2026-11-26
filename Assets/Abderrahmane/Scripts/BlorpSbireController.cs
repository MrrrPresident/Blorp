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
    public int vieMax = 28;
    public int petitSlashMin = 4;
    public int petitSlashMax = 5;
    public int grosSlashMin = 10;
    public int grosSlashMax = 12;
    private Animator blorpAnim;
    private AudioSource blorpAudio;
    private PointsDeVie vie;
    private bool estTransforme = false;
    private bool estDemasque = false;

    void Start()
    {
        blorpAnim = GetComponent<Animator>();
        blorpAudio = GetComponent<AudioSource>();
        petitSlashAction.Enable();
        grosSlashAction.Enable();
        vie = new PointsDeVie(vieMax);

        if (barreDeVie != null)
        {
            barreDeVie.maxValue = vie.ObtenirVieMax();
        }
        MettreAJourBarreDeVie();
    }

    void Update()


    {

        if (petitSlashAction.triggered)
        {
            // + 1 car le maximum de Random.Range est exclu
            RecevoirAttaque(Random.Range(petitSlashMin, petitSlashMax + 1));
        }
        if (grosSlashAction.triggered)
        {
            RecevoirAttaque(Random.Range(grosSlashMin, grosSlashMax + 1));
        }
    }

    public void RecevoirAttaque(int degats)
    {
        vie.RecevoirDegats(degats);
        MettreAJourBarreDeVie();
        Debug.Log("Slime : " + vie.ObtenirVie() + " PV");

        if (vie.EstMort())
        {
            Destroy(gameObject);
        }
        else if (estTransforme && !estDemasque)
        {
            Demasquer();
        }
        else if (vie.EstAMoitie() && !estTransforme)
        {
            Transformer();
        }



    }

    private void MettreAJourBarreDeVie()
    {
        if (barreDeVie == null)
        {
            return;
        }
        barreDeVie.value = vie.ObtenirVie();
        if (vie.EstMort())
        {
            barreDeVie.fillRect.gameObject.SetActive(false);
        }
    }

    private void Transformer()
    {
        estTransforme = true;
        blorpAnim.SetTrigger("Transformer");
        effetLiquefaction.Play();
        blorpAudio.PlayOneShot(sonLiquefaction, 1.0f);
    }

    private void Demasquer()
    {
        estDemasque = true;
        blorpAnim.SetTrigger("Demasquer");
        effetLiquefaction.Play();
        blorpAudio.PlayOneShot(sonLiquefaction, 1.0f);
    }
}
