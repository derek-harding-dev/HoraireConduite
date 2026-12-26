using System.ComponentModel.DataAnnotations;

namespace HoraireConduite.Models;

public class Moniteur
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Le nom est obligatoire.")]
    [StringLength(100)]
    public string Nom { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le courriel est obligatoire.")]
    [EmailAddress(ErrorMessage = "Courriel invalide.")]
    public string Courriel { get; set; } = string.Empty;

    [Phone(ErrorMessage = "Téléphone invalide.")]
    public string? Telephone { get; set; }

    public ICollection<RendezVous> RendezVous { get; set; } = new List<RendezVous>();
}
