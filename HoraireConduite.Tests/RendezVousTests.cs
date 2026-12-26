using HoraireConduite.Controllers;
using HoraireConduite.Data;
using HoraireConduite.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace HoraireConduite.Tests;

// Tests de la règle métier : un moniteur ne peut pas avoir deux cours qui se chevauchent.
public class RendezVousTests
{
    private static AppDbContext NouveauContexte()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        var contexte = new AppDbContext(options);
        contexte.Eleves.Add(new Eleve { Id = 1, Nom = "Marie Tremblay", Courriel = "marie@exemple.ca" });
        contexte.Moniteurs.Add(new Moniteur { Id = 1, Nom = "Alain Bergeron", Courriel = "alain@exemple.ca" });
        contexte.Moniteurs.Add(new Moniteur { Id = 2, Nom = "Nathalie Roy", Courriel = "nathalie@exemple.ca" });
        contexte.SaveChanges();
        return contexte;
    }

    private static RendezVous Cours(int moniteurId, int heure, int minute = 0, int duree = 60) => new()
    {
        EleveId = 1,
        MoniteurId = moniteurId,
        Debut = new DateTime(2027, 1, 5, heure, minute, 0),
        DureeMinutes = duree
    };

    [Fact]
    public async Task Create_SansConflit_AccepteLeRendezVous()
    {
        using var contexte = NouveauContexte();
        var controleur = new RendezVousController(contexte);

        var resultat = await controleur.Create(Cours(moniteurId: 1, heure: 9));

        Assert.IsType<RedirectToActionResult>(resultat);
        Assert.Equal(1, await contexte.RendezVous.CountAsync());
    }

    [Fact]
    public async Task Create_ChevauchementMemeMoniteur_RefuseLeRendezVous()
    {
        using var contexte = NouveauContexte();
        contexte.RendezVous.Add(Cours(moniteurId: 1, heure: 9));
        await contexte.SaveChangesAsync();
        var controleur = new RendezVousController(contexte);

        // Deuxième cours à 9 h 30 avec le même moniteur : conflit.
        var resultat = await controleur.Create(Cours(moniteurId: 1, heure: 9, minute: 30));

        Assert.IsType<ViewResult>(resultat);
        Assert.False(controleur.ModelState.IsValid);
        Assert.Equal(1, await contexte.RendezVous.CountAsync());
    }

    [Fact]
    public async Task Create_MemeHeureAutreMoniteur_AccepteLeRendezVous()
    {
        using var contexte = NouveauContexte();
        contexte.RendezVous.Add(Cours(moniteurId: 1, heure: 9));
        await contexte.SaveChangesAsync();
        var controleur = new RendezVousController(contexte);

        var resultat = await controleur.Create(Cours(moniteurId: 2, heure: 9));

        Assert.IsType<RedirectToActionResult>(resultat);
        Assert.Equal(2, await contexte.RendezVous.CountAsync());
    }

    [Fact]
    public async Task Create_CoursDosADos_AccepteLeRendezVous()
    {
        using var contexte = NouveauContexte();
        contexte.RendezVous.Add(Cours(moniteurId: 1, heure: 9)); // 9 h à 10 h
        await contexte.SaveChangesAsync();
        var controleur = new RendezVousController(contexte);

        var resultat = await controleur.Create(Cours(moniteurId: 1, heure: 10));

        Assert.IsType<RedirectToActionResult>(resultat);
        Assert.Equal(2, await contexte.RendezVous.CountAsync());
    }

    [Fact]
    public void Fin_EstCalculeeSelonLaDuree()
    {
        var rdv = Cours(moniteurId: 1, heure: 9, duree: 90);
        Assert.Equal(new DateTime(2027, 1, 5, 10, 30, 0), rdv.Fin);
    }
}
