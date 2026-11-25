using NUnit.Framework;
using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public class AtelierConfigTests
{
    [Test]
    public void TestBlorpSbireConfig()
    {
        // Arrange
        const string scenePath = "Assets/Abderrahmane/Atelier.unity";

        // Act
        SceneAsset sceneAsset = AssetDatabase.LoadAssetAtPath<SceneAsset>(scenePath);

        // Assert
        Assert.IsNotNull(sceneAsset, $"Aucune scène n'a été trouvée à l'emplacement {scenePath}");

        // Act
        var scene = EditorSceneManager.OpenScene(scenePath);

        // Assert
        Assert.IsTrue(scene.isLoaded, "La scène n'est pas chargée");

        // Arrange
        string expectedName = "BlorpSbire";
        GameObject[] rootObjects = scene.GetRootGameObjects();

        // Act
        GameObject blorp = Array.Find(
            rootObjects,
            gameObject => gameObject.name == expectedName
        );

        // Assert
        Assert.IsNotNull(blorp, $"Aucun GameObject racine n'a été trouvé avec le nom {expectedName}");

        // 1. L'Animator utilise le contrôleur BlorpSbire
        // Arrange
        string expectedController = "BlorpSbire";

        // Act
        Animator animator = blorp.GetComponent<Animator>();

        // Assert
        Assert.IsNotNull(animator, "Le BlorpSbire n'a pas d'Animator");
        Assert.IsNotNull(animator.runtimeAnimatorController, "L'Animator n'a pas de contrôleur");
        Assert.AreEqual(expectedController, animator.runtimeAnimatorController.name,
            "L'Animator n'utilise pas le bon contrôleur");

        // 2. Le son ne joue pas au démarrage
        // Act
        AudioSource audioSource = blorp.GetComponent<AudioSource>();

        // Assert
        Assert.IsNotNull(audioSource, "Le BlorpSbire n'a pas d'AudioSource");
        Assert.IsFalse(audioSource.playOnAwake, "Le son ne doit pas jouer au démarrage");

        // 3. Les particules : une seule giclée, pas au démarrage
        // Act
        ParticleSystem particules = blorp.GetComponentInChildren<ParticleSystem>();

        // Assert
        Assert.IsNotNull(particules, "Le BlorpSbire n'a pas d'effet de particules");
        Assert.IsFalse(particules.main.loop, "Les particules ne doivent pas boucler");
        Assert.IsFalse(particules.main.playOnAwake, "Les particules ne doivent pas jouer au démarrage");
    }
}
    

