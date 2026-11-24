using UnityEngine;

public class PointsDeVie
{
    private int vieMax;
    private int vie;

    public PointsDeVie(int vieMax)
    {
        this.vieMax = vieMax;
        vie = vieMax;
    }

    public void RecevoirDegats(int degats)
    {
        vie = vie - degats;
        if (vie < 0)
        {
            vie = 0;
        }
    }

    public int ObtenirVie()
    {
        return vie;
    }

    public int ObtenirVieMax()
    {
        return vieMax;
    }

    public bool EstMort()
    {
        return vie == 0;
    }

    public bool EstAMoitie()
    {
        return vie <= vieMax / 2;
    }
}