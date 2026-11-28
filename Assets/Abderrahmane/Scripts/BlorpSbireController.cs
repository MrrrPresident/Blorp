using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class BlorpSbireController : MonoBehaviour
{
    public InputAction petitSlashAction;
    public InputAction grosSlashAction;
    public InputAction Attract;
    public ParticleSystem effetLiquefaction;
    public AudioClip sonLiquefaction;
    public Slider barreDeVie;

    public Transform sorciere;
    private Vector3 positionDepart;
    private int compteurEchanges;
    private int nombreEchanges;
    private bool attractLance = false;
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
        Attract.Enable();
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

        if (Attract.triggered)
        {
            LancerAttract();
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
        if (attractLance)
        {
            sorciere.position = positionDepart;
            sorciere.GetComponent<SpriteRenderer>().flipX = false;
        }
    }

    public void LancerAttract()
    {
        attractLance = true;
        positionDepart = sorciere.position;
        sorciere.position = transform.position + new Vector3(0, 1.5f, 0);
        sorciere.GetComponent<SpriteRenderer>().flipX = true;

        Transformer();
        compteurEchanges = 0;
        nombreEchanges = Random.Range(8, 10);
        InvokeRepeating(nameof(Echanger), 1f, 0.1f);
    }

    private void Echanger()
    {
        Vector3 temp = transform.position;
        transform.position = sorciere.position;
        sorciere.position = temp;

        compteurEchanges = compteurEchanges + 1;
        if (compteurEchanges == nombreEchanges)
        {
            CancelInvoke(nameof(Echanger));
        }
    }
}
