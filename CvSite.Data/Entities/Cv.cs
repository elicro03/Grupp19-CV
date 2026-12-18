using System.ComponentModel.DataAnnotations;

namespace CvSite.Data.Entities;

/// <summary>
/// Ett CV. Varje användare har högst ett CV (en-till-en), som i sin tur
/// har kompetenser, utbildningar och tidigare erfarenheter.
/// </summary>
public class Cv
{
    public int Id { get; set; }

    [StringLength(1000, ErrorMessage = "Sammanfattningen får vara högst {1} tecken.")]
    [Display(Name = "Om mig")]
    public string? Summary { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;
    public ApplicationUser User { get; set; } = null!;

    public ICollection<Skill> Skills { get; set; } = new List<Skill>();
    public ICollection<Education> Educations { get; set; } = new List<Education>();
    public ICollection<Experience> Experiences { get; set; } = new List<Experience>();
}
