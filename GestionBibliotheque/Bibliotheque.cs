using System;
using System.Collections.Generic;
using System.Linq;

public class Bibliotheque
{
    private List<Livre> livres = new List<Livre>();

    public void AjouterLivre(Livre livre)
    {
        livres.Add(livre);
    }

    public void SupprimerLivre(string titre)
    {
        var livre = RechercherLivre(titre);
        if (livre != null) livres.Remove(livre);
    }

    public Livre RechercherLivre(string titre)
    {
        return livres.FirstOrDefault(l => l.Titre.ToLower() == titre.ToLower());
    }

    public void EmprunterLivre(string titre, string nom)
    {
        var livre = RechercherLivre(titre);

        if (livre == null || !livre.EstDisponible) return;

        livre.EstDisponible = false;
        livre.NomEmprunteur = nom;
        livre.DateEmprunt = DateTime.Now;
        livre.DateRetour = DateTime.Now.AddDays(14);
    }

    public void RetournerLivre(string titre)
    {
        var livre = RechercherLivre(titre);

        if (livre == null || livre.EstDisponible) return;

        livre.EstDisponible = true;
        livre.NomEmprunteur = null;
        livre.DateEmprunt = null;
        livre.DateRetour = null;
    }

    public void AfficherLivres()
    {
        foreach (var l in livres)
            Console.WriteLine(l);
    }
}