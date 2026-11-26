using NUnit.Framework;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

public class AtelierPlayModeTests
{
    const string scenePath = "Assets/Abderrahmane/Atelier.unity";
    const string nomSlime = "BlorpSbire";

    // Charge la scène Atelier et laisse passer une frame pour que Start() s'exécute
    private IEnumerator ChargerAtelier()
    {
        var op = SceneManager.LoadSceneAsync(scenePath, LoadSceneMode.Single);
        while (!op.isDone) yield return null;

        Scene scene = SceneManager.GetActiveScene();
        Assert.IsTrue(scene.isLoaded, "La scène n'est pas chargée");

        yield return null;
    }

    [UnityTest]
    public IEnumerator TestBlorpSbireNeSeTransformePasAvantMiVie()
    {
        // Arrange
        yield return ChargerAtelier();
        GameObject blorp = GameObject.Find(nomSlime);
        Assert.IsNotNull(blorp, $"Aucun GameObject actif n'a été trouvé avec le nom {nomSlime}");
        ParticleSystem particules = blorp.GetComponentInChildren<ParticleSystem>();
        Assert.IsNotNull(particules, "Le BlorpSbire n'a pas de particules");

        // Act : 13 dégâts font tomber le slime à 15 PV sur 28 (juste au-dessus de la moitié)
        blorp.SendMessage("RecevoirAttaque", 13);
        yield return null;

        // Assert
        Assert.IsFalse(particules.isPlaying, "À 15 PV, le slime ne doit pas encore se transformer");
    }

    [UnityTest]
    public IEnumerator TestBlorpSbireSeTransformeAMiVie()
    {
        // Arrange
        yield return ChargerAtelier();
        GameObject blorp = GameObject.Find(nomSlime);
        Assert.IsNotNull(blorp, $"Aucun GameObject actif n'a été trouvé avec le nom {nomSlime}");
        Animator animator = blorp.GetComponent<Animator>();
        ParticleSystem particules = blorp.GetComponentInChildren<ParticleSystem>();
        Assert.IsNotNull(animator, "Le BlorpSbire n'a pas d'Animator");
        Assert.IsNotNull(particules, "Le BlorpSbire n'a pas de particules");
        Assert.IsFalse(animator.GetCurrentAnimatorStateInfo(0).IsName("Liquefaction"),
            "Le slime ne doit pas être transformé avant l'attaque");

        // Act : 14 dégâts font tomber le slime à 14 PV sur 28 (exactement la moitié)
        blorp.SendMessage("RecevoirAttaque", 14);
        yield return null;

        // Assert : les particules jouent
        Assert.IsTrue(particules.isPlaying, "À 14 PV, les particules doivent jouer pendant la transformation");

        // Act : attendre que l'Animator arrive dans l'état Liquefaction (2 secondes maximum)
        float limite = Time.time + 2f;
        while (!animator.GetCurrentAnimatorStateInfo(0).IsName("Liquefaction") && Time.time < limite)
        {
            yield return null;
        }

        // Assert : l'Animator est dans l'état Liquefaction
        Assert.IsTrue(animator.GetCurrentAnimatorStateInfo(0).IsName("Liquefaction"),
            "L'Animator doit être dans l'état Liquefaction");
    }
}
