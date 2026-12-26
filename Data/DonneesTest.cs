using HoraireConduite.Models;
using Microsoft.EntityFrameworkCore;

namespace HoraireConduite.Data
{
    // Données fictives pour tester l'application (aucune vraie personne).
    public static class DonneesTest
    {
        public static void Initialiser(AppDbContext contexte)
        {
            contexte.Database.Migrate();

            if (!contexte.Eleves.Any())
            {
                contexte.Eleves.AddRange(
                    new Eleve { Nom = "Marie Tremblay", Courriel = "marie.tremblay@exemple.ca", Telephone = "514-555-0101" },
                    new Eleve { Nom = "Jean Côté", Courriel = "jean.cote@exemple.ca", Telephone = "514-555-0102" },
                    new Eleve { Nom = "Sophie Gagnon", Courriel = "sophie.gagnon@exemple.ca", Telephone = "450-555-0103" },
                    new Eleve { Nom = "Lucas Bouchard", Courriel = "lucas.bouchard@exemple.ca", Telephone = "450-555-0104" },
                    new Eleve { Nom = "Emma Fortin", Courriel = "emma.fortin@exemple.ca", Telephone = "438-555-0105" },
                    new Eleve { Nom = "Noah Pelletier", Courriel = "noah.pelletier@exemple.ca", Telephone = "438-555-0106" });
            }

            if (!contexte.Moniteurs.Any())
            {
                contexte.Moniteurs.AddRange(
                    new Moniteur { Nom = "Alain Bergeron", Courriel = "alain.bergeron@exemple.ca", Telephone = "514-555-0201" },
                    new Moniteur { Nom = "Nathalie Roy", Courriel = "nathalie.roy@exemple.ca", Telephone = "514-555-0202" },
                    new Moniteur { Nom = "Patrick Simard", Courriel = "patrick.simard@exemple.ca", Telephone = "450-555-0203" },
                    new Moniteur { Nom = "Julie Morin", Courriel = "julie.morin@exemple.ca", Telephone = "450-555-0204" });
            }

            contexte.SaveChanges();
        }
    }
}
