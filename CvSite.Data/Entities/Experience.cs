using System.ComponentModel.DataAnnotations;

namespace CvSite.Data.Entities;

/// <summary>En tidigare erfarenhet i ett CV, t.ex. "Kassör" på "ICA".</summary>
public class Experience
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Arbetsgivare måste anges.")]
    [StringLength(100, ErrorMessage = "Arbetsgivarens namn får vara högst {1} tecken.")]
    [Display(Name = "Arbetsgivare")]
    public string Employer { get; set; } = string.Empty;

    [Required(ErrorMessage = "Roll måste anges.")]
    [StringLength(100, ErrorMessage = "Rollen får vara högst {1} tecken.")]
    [Display(Name = "Roll")]
    public string Role { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "Beskrivningen får vara högst {1} tecken.")]
    [Display(Name = "Beskrivning")]
    public string? Description { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Startdatum")]
    public DateTime StartDate { get; set; }

    /// <summary>Null betyder att anställningen pågår.</summary>
    [DataType(DataType.Date)]
    [Display(Name = "Slutdatum")]
    public DateTime? EndDate { get; set; }

    public int CvId { get; set; }
    public Cv Cv { get; set; } = null!;
}
