using NUnit.Framework;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

public class AtelierPlayModeTests
{
    [UnityTest]
    public IEnumerator TestBlorpSbireSeTransformeAMiVie()
    {
        // Arrange
        const string scenePath = "Assets/Abderrahmane/Atelier.unity";

        var op = SceneManager.LoadSceneAsync(scenePath, LoadSceneMode.Single);
        while (!op.isDone) yield return null;

        Scene scene = SceneManager.GetActiveScene();
        Assert.IsTrue(scene.isLoaded, "La scène n'est pas chargée");

        string expectedName = "BlorpSbire";
        GameObject blorp = GameObject.Find(expectedName);
        Assert.IsNotNull(blorp, $"Aucun GameObject actif n'a été trouvé avec le nom {expectedName}");

        Animator animator = blorp.GetComponent<Animator>();
        ParticleSystem particules = blorp.GetComponentInChildren<ParticleSystem>();
        Assert.IsNotNull(animator, "Le BlorpSbire n'a pas d'Animator");
        Assert.IsNotNull(particules, "Le BlorpSbire n'a pas de particules");

        // Laisse passer une frame pour que Start() s'exécute
        yield return null;

        // Avant l'attaque, le slime n'est pas transformé
        Assert.IsFalse(animator.GetCurrentAnimatorStateInfo(0).IsName("Liquefaction"),
            "Le slime ne doit pas être transformé avant l'attaque");
        Assert.IsFalse(particules.isPlaying, "Les particules ne doivent pas jouer avant l'attaque");

        // Act : 13 dégâts font tomber le slime à 15 PV sur 28 (juste au-dessus de la moitié)
        blorp.SendMessage("RecevoirAttaque", 13);
        yield return null;

        // Assert : à 15 PV, il ne doit pas encore se transformer
        Assert.IsFalse(particules.isPlaying, "À 15 PV, le slime ne doit pas encore se transformer");

        // Act : 1 dégât de plus fait tomber le slime à 14 PV sur 28 (exactement la moitié)
        blorp.SendMessage("RecevoirAttaque", 1);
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
