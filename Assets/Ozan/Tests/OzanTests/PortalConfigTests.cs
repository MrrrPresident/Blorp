using NUnit.Framework;
using System;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

public class PortalConfigTests
{
    const string prefabPath = "Assets/Prefab/Interactive/Portal.prefab";

    private GameObject ChargerPortal()
    {
        GameObject portal = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
        Assert.IsNotNull(portal, $"Aucun prefab n'a été trouvé à l'emplacement {prefabPath}");
        return portal;
    }

    [Test]
    public void TestPortalAnimatorConfig()
    {
        // Arrange
        GameObject portal = ChargerPortal();

        // Act
        Animator animator = portal.GetComponent<Animator>();

        // Assert : 1. le bon contrôleur
        Assert.IsNotNull(animator, "Le portail n'a pas d'Animator");
        var controller = animator.runtimeAnimatorController as AnimatorController;
        Assert.IsNotNull(controller, "L'Animator n'a pas de contrôleur");
        Assert.AreEqual("Portal", controller.name, "L'Animator n'utilise pas le bon contrôleur");

        // Assert : 2. le paramètre booléen PlayerNear
        AnimatorControllerParameter playerNear = Array.Find(controller.parameters, p => p.name == "PlayerNear");
        Assert.IsNotNull(playerNear, "Le contrôleur n'a pas de paramètre PlayerNear");
        Assert.AreEqual(AnimatorControllerParameterType.Bool, playerNear.type, "PlayerNear doit être un Bool");

        // Assert : 3. les états Idle et Active, Active plus rapide
        ChildAnimatorState[] etats = controller.layers[0].stateMachine.states;
        AnimatorState idle = Array.Find(etats, e => e.state.name == "Idle").state;
        AnimatorState active = Array.Find(etats, e => e.state.name == "Active").state;
        Assert.IsNotNull(idle, "Il manque l'état Idle");
        Assert.IsNotNull(active, "Il manque l'état Active");
        Assert.Greater(active.speed, idle.speed, "Le portail doit tourner plus vite dans l'état Active");
    }

    [Test]
    public void TestPortalZoneEtEffetsConfig()
    {
        // Arrange
        GameObject portal = ChargerPortal();

        // Act
        CircleCollider2D zone = portal.GetComponent<CircleCollider2D>();
        AudioSource son = portal.GetComponent<AudioSource>();
        ParticleSystem aura = portal.GetComponentInChildren<ParticleSystem>();

        // Assert : 1. la zone d'approche est un trigger
        Assert.IsNotNull(zone, "Le portail n'a pas de CircleCollider2D");
        Assert.IsTrue(zone.isTrigger, "La zone du portail doit être un trigger, sinon elle bloque le joueur");
        Assert.Greater(zone.radius, 0f, "Le rayon de la zone doit être positif");

        // Assert : 2. le son et l'aura attendent que le portail soit visible
        Assert.IsNotNull(son, "Le portail n'a pas d'AudioSource");
        Assert.IsFalse(son.playOnAwake, "Le son ne doit pas jouer au démarrage");
        Assert.IsNotNull(aura, "Le portail n'a pas d'aura (ParticleSystem)");
        Assert.IsFalse(aura.main.playOnAwake, "L'aura ne doit pas jouer au démarrage");

        // Assert : 3. les scripts du portail (par nom : ils sont dans Assembly-CSharp)
        Assert.IsNotNull(portal.GetComponent("PortalAura"), "Il manque le script PortalAura");
        Assert.IsNotNull(portal.GetComponent("PortalTeleport"), "Il manque le script PortalTeleport");
    }
}
