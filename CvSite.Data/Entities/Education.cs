using System.ComponentModel.DataAnnotations;

namespace CvSite.Data.Entities;

/// <summary>En utbildning i ett CV, t.ex. "Systemvetenskap" vid "Örebro universitet".</summary>
public class Education
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Skola måste anges.")]
    [StringLength(100, ErrorMessage = "Skolans namn får vara högst {1} tecken.")]
    [Display(Name = "Skola")]
    public string School { get; set; } = string.Empty;

    [Required(ErrorMessage = "Utbildning måste anges.")]
    [StringLength(100, ErrorMessage = "Utbildningens namn får vara högst {1} tecken.")]
    [Display(Name = "Utbildning")]
    public string Program { get; set; } = string.Empty;

    [Range(1950, 2100, ErrorMessage = "Ange ett giltigt startår.")]
    [Display(Name = "Startår")]
    public int StartYear { get; set; }

    /// <summary>Null betyder att utbildningen pågår.</summary>
    [Range(1950, 2100, ErrorMessage = "Ange ett giltigt slutår.")]
    [Display(Name = "Slutår")]
    public int? EndYear { get; set; }

    public int CvId { get; set; }
    public Cv Cv { get; set; } = null!;
}
