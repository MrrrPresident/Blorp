using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class PointsDeVieTests
{
    [Test]
    public void TestConstructeurWhenVieMax28()
    {
        // Arrange et Act
        PointsDeVie vie = new PointsDeVie(28);

        // Assert
        Assert.AreEqual(28, vie.ObtenirVie(), "La vie doit commencer pleine");
        Assert.AreEqual(28, vie.ObtenirVieMax(), "La vie max doit être 28");
    }

    [Test]
    public void TestRecevoirDegatsWhenDegats5()
    {
        // Arrange
        PointsDeVie vie = new PointsDeVie(28);

        // Act
        vie.RecevoirDegats(5);

        // Assert
        Assert.AreEqual(23, vie.ObtenirVie(), "28 - 5 doit donner 23");
    }

    [Test]
    public void TestRecevoirDegatsWhenDegatsPlusGrandsQueVie()
    {
        // Arrange
        PointsDeVie vie = new PointsDeVie(28);

        // Act
        vie.RecevoirDegats(40);

        // Assert
        Assert.AreEqual(0, vie.ObtenirVie(), "La vie ne doit jamais être négative");
    }

    [Test]
    public void TestEstMortWhenVieAZero()
    {
        // Arrange
        PointsDeVie vie = new PointsDeVie(28);

        // Act
        vie.RecevoirDegats(28);

        // Assert
        Assert.IsTrue(vie.EstMort(), "À 0 PV, le slime doit être mort");
    }

    [Test]
    public void TestEstMortWhenVieRestante()
    {
        // Arrange
        PointsDeVie vie = new PointsDeVie(28);

        // Act
        vie.RecevoirDegats(27);

        // Assert
        Assert.IsFalse(vie.EstMort(), "À 1 PV, le slime ne doit pas être mort");
    }

    [Test]
    public void TestEstAMoitieWhenVieA14()
    {
        // Arrange
        PointsDeVie vie = new PointsDeVie(28);

        // Act
        vie.RecevoirDegats(14);

        // Assert
        Assert.IsTrue(vie.EstAMoitie(), "À 14 PV sur 28, le slime est à la moitié");
    }

    [Test]
    public void TestEstAMoitieWhenVieA15()
    {
        // Arrange
        PointsDeVie vie = new PointsDeVie(28);

        // Act
        vie.RecevoirDegats(13);

        // Assert
        Assert.IsFalse(vie.EstAMoitie(), "À 15 PV sur 28, le slime n'est pas encore à la moitié");
    }
}
