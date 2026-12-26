using System.ComponentModel.DataAnnotations;

namespace HoraireConduite.Models;

public class RendezVous
{
    public int Id { get; set; }

    public int EleveId { get; set; }
    public Eleve? Eleve { get; set; }

    public int MoniteurId { get; set; }
    public Moniteur? Moniteur { get; set; }

    [Required(ErrorMessage = "La date et l'heure sont obligatoires.")]
    public DateTime Debut { get; set; }

    [Range(15, 240, ErrorMessage = "La durée doit être entre 15 et 240 minutes.")]
    public int DureeMinutes { get; set; } = 60;

    public DateTime Fin => Debut.AddMinutes(DureeMinutes);
}
