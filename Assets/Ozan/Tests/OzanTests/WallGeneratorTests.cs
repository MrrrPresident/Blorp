using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

// Règles de la génération de map (classe WallGenerator, assembly MapMinimal)
public class WallGeneratorTests
{
    // Sol rectangulaire de largeur x hauteur, coin bas-gauche en (0, 0)
    private static HashSet<Vector2Int> Rectangle(int largeur, int hauteur)
    {
        var sol = new HashSet<Vector2Int>();
        for (int x = 0; x < largeur; x++)
            for (int y = 0; y < hauteur; y++)
                sol.Add(new Vector2Int(x, y));
        return sol;
    }

    [Test]
    public void TestMurFinEntreDeuxSolsEstRempli()
    {
        // Arrange : deux cases de sol séparées par un mur d'une seule case
        var sol = new HashSet<Vector2Int> { new Vector2Int(0, 0), new Vector2Int(2, 0) };

        // Act
        HashSet<Vector2Int> ajoutees = WallGenerator.FillThinWalls(sol);

        // Assert
        Assert.IsTrue(ajoutees.Contains(new Vector2Int(1, 0)), "Le mur d'une case doit devenir du sol");
        Assert.IsTrue(sol.Contains(new Vector2Int(1, 0)), "La case remplie doit aussi être ajoutée au sol");
    }

    [Test]
    public void TestMurEpaisDeDeuxCasesReste()
    {
        // Arrange : deux cases de sol séparées par un mur de deux cases
        var sol = new HashSet<Vector2Int> { new Vector2Int(0, 0), new Vector2Int(3, 0) };

        // Act
        HashSet<Vector2Int> ajoutees = WallGenerator.FillThinWalls(sol);

        // Assert
        Assert.AreEqual(0, ajoutees.Count, "Un mur de deux cases a des tuiles de rive : il ne doit pas être rempli");
    }

    [Test]
    public void TestSalleRectangulaireNeChangePas()
    {
        // Arrange
        var sol = Rectangle(5, 4);

        // Act
        HashSet<Vector2Int> ajoutees = WallGenerator.FillThinWalls(sol);

        // Assert
        Assert.AreEqual(0, ajoutees.Count, "Une salle sans mur fin ne doit pas changer");
        Assert.AreEqual(20, sol.Count);
    }

    [Test]
    public void TestAucunObstacleAvecDensiteZero()
    {
        // Act
        HashSet<Vector2Int> obstacles = WallGenerator.PickObstaclePositions(Rectangle(9, 9), 0f);

        // Assert
        Assert.AreEqual(0, obstacles.Count, "Densité 0 : aucun obstacle");
    }

    [Test]
    public void TestChaqueObstaclePeutEtreContourne()
    {
        // Arrange : graine fixe pour que le test donne toujours le même résultat
        Random.InitState(42);
        var sol = Rectangle(9, 9);

        // Act
        HashSet<Vector2Int> obstacles = WallGenerator.PickObstaclePositions(sol, 0.5f);

        // Assert : sinon le test passerait sans rien vérifier
        Assert.Greater(obstacles.Count, 0, "Avec une densité de 0.5, au moins un obstacle doit être placé");
        foreach (var obstacle in obstacles)
        {
            foreach (var direction in Direction2d.eightDirectionList)
            {
                var voisin = obstacle + direction;
                Assert.IsTrue(sol.Contains(voisin), $"L'obstacle {obstacle} touche un mur en {voisin}");
                Assert.IsFalse(obstacles.Contains(voisin), $"Les obstacles {obstacle} et {voisin} se touchent");
            }
        }
    }
}
