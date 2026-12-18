using System.ComponentModel.DataAnnotations;

namespace CvSite.Data.Entities;

/// <summary>
/// Ett projekt som användare kan koppla till sina profiler.
/// Bara skaparen får redigera projektet (G-krav 9).
/// </summary>
public class Project
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Titel måste anges.")]
    [StringLength(100, ErrorMessage = "Titeln får vara högst {1} tecken.")]
    [Display(Name = "Titel")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Beskrivning måste anges.")]
    [StringLength(2000, ErrorMessage = "Beskrivningen får vara högst {1} tecken.")]
    [Display(Name = "Beskrivning")]
    public string Description { get; set; } = string.Empty;

    [Display(Name = "Skapad")]
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    [Required]
    public string CreatorId { get; set; } = string.Empty;
    public ApplicationUser Creator { get; set; } = null!;

    /// <summary>Användare som har valt att de ingått i projektet.</summary>
    public ICollection<UserProject> Members { get; set; } = new List<UserProject>();
}
