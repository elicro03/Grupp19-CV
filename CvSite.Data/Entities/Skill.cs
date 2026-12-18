using System.ComponentModel.DataAnnotations;

namespace CvSite.Data.Entities;

/// <summary>En kompetens i ett CV, t.ex. "ASP.NET" eller "Fullstack".</summary>
public class Skill
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Kompetensen måste ha ett namn.")]
    [StringLength(50, ErrorMessage = "Kompetensen får vara högst {1} tecken.")]
    [Display(Name = "Kompetens")]
    public string Name { get; set; } = string.Empty;

    public int CvId { get; set; }
    public Cv Cv { get; set; } = null!;
}
