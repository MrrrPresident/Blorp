using NUnit.Framework;
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;
#if UNITY_EDITOR
using UnityEditor;
#endif

// On place le prefab du portail et un faux joueur dans une scène vide, puis on déplace le joueur.
public class PortalPlayModeTests
{
    const string prefabPath = "Assets/Prefab/Interactive/Portal.prefab";
    private GameObject portal;
    private GameObject joueur;

    [UnitySetUp]
    public IEnumerator Preparer()
    {
#if UNITY_EDITOR
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
#else
        GameObject prefab = null;
#endif
        Assert.IsNotNull(prefab, $"Aucun prefab n'a été trouvé à l'emplacement {prefabPath}");
        portal = Object.Instantiate(prefab, Vector3.zero, Quaternion.identity);

        // Même configuration que le vrai joueur : tag Player, Rigidbody2D sans gravité, collider
        joueur = new GameObject("JoueurTest") { tag = "Player" };
        joueur.transform.position = new Vector3(20f, 0f, 0f); // loin du portail
        joueur.AddComponent<Rigidbody2D>().gravityScale = 0f;
        joueur.AddComponent<BoxCollider2D>();

        yield return new WaitForFixedUpdate(); // Start() et une première étape de physique
    }

    [UnityTearDown]
    public IEnumerator Nettoyer()
    {
        Object.Destroy(portal);
        Object.Destroy(joueur);
        yield return null;
    }

    private IEnumerator DeplacerJoueur(Vector3 position)
    {
        joueur.GetComponent<Rigidbody2D>().position = position;
        yield return new WaitForFixedUpdate(); // la physique détecte l'entrée / la sortie du trigger
        yield return new WaitForFixedUpdate();
    }

    private IEnumerator AttendreEtat(Animator animator, string etat)
    {
        float limite = Time.time + 2f;
        while (!animator.GetCurrentAnimatorStateInfo(0).IsName(etat) && Time.time < limite)
            yield return null;
    }

    private GameObject BoutonEntrer()
    {
        Transform bouton = Array.Find(portal.GetComponentsInChildren<Transform>(true), t => t.name == "EnterButton");
        Assert.IsNotNull(bouton, "Le portail n'a pas d'EnterButton");
        return bouton.gameObject;
    }

    [UnityTest]
    public IEnumerator TestApprocheActiveLePortail()
    {
        // Arrange
        Animator animator = portal.GetComponent<Animator>();
        GameObject bouton = BoutonEntrer();
        Assert.IsFalse(animator.GetBool("PlayerNear"), "Loin du portail, PlayerNear doit être faux");
        Assert.IsFalse(bouton.activeSelf, "Loin du portail, le bouton doit être caché");

        // Act : le joueur entre dans la zone
        yield return DeplacerJoueur(portal.transform.position);
        yield return AttendreEtat(animator, "Active");

        // Assert
        Assert.IsTrue(animator.GetBool("PlayerNear"), "Près du portail, PlayerNear doit être vrai");
        Assert.IsTrue(animator.GetCurrentAnimatorStateInfo(0).IsName("Active"), "L'Animator doit passer dans l'état Active");
        Assert.IsTrue(bouton.activeSelf, "Près du portail, le bouton doit apparaître");
    }

    [UnityTest]
    public IEnumerator TestEloignementRemetLePortailAuRepos()
    {
        // Arrange : le joueur est près du portail
        Animator animator = portal.GetComponent<Animator>();
        GameObject bouton = BoutonEntrer();
        yield return DeplacerJoueur(portal.transform.position);
        yield return AttendreEtat(animator, "Active");

        // Act : le joueur repart loin
        yield return DeplacerJoueur(new Vector3(20f, 0f, 0f));
        yield return AttendreEtat(animator, "Idle");

        // Assert
        Assert.IsFalse(animator.GetBool("PlayerNear"), "Après le départ du joueur, PlayerNear doit redevenir faux");
        Assert.IsTrue(animator.GetCurrentAnimatorStateInfo(0).IsName("Idle"), "L'Animator doit revenir dans l'état Idle");
        Assert.IsFalse(bouton.activeSelf, "Après le départ du joueur, le bouton doit disparaître");
    }
}
