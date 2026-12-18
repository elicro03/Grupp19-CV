namespace CvSite.Data.Entities;

/// <summary>
/// Kopplingstabell (många-till-många) mellan användare och de projekt
/// de har valt att de ingått i. Primärnyckeln är (UserId, ProjectId).
/// </summary>
public class UserProject
{
    public string UserId { get; set; } = string.Empty;
    public ApplicationUser User { get; set; } = null!;

    public int ProjectId { get; set; }
    public Project Project { get; set; } = null!;

    public DateTime JoinedAt { get; set; } = DateTime.Now;
}
