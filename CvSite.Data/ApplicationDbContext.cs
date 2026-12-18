using CvSite.Data.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CvSite.Data;

/// <summary>
/// Databaskontexten. Ärver från IdentityDbContext så att Identitys tabeller
/// (AspNetUsers, AspNetRoles m.fl.) hamnar i samma databas som våra egna.
/// </summary>
public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Cv> Cvs => Set<Cv>();
    public DbSet<Skill> Skills => Set<Skill>();
    public DbSet<Education> Educations => Set<Education>();
    public DbSet<Experience> Experiences => Set<Experience>();
    public DbSet<Project> Projects => Set<Project>();
    public DbSet<UserProject> UserProjects => Set<UserProject>();
    public DbSet<Message> Messages => Set<Message>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        // Identitys egen konfiguration måste köras först.
        base.OnModelCreating(builder);

        // En användare har högst ett CV.
        builder.Entity<Cv>()
            .HasOne(c => c.User)
            .WithOne(u => u.Cv)
            .HasForeignKey<Cv>(c => c.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        // Sammansatt primärnyckel för kopplingstabellen.
        builder.Entity<UserProject>()
            .HasKey(up => new { up.UserId, up.ProjectId });

        builder.Entity<UserProject>()
            .HasOne(up => up.User)
            .WithMany(u => u.ProjectMemberships)
            .HasForeignKey(up => up.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<UserProject>()
            .HasOne(up => up.Project)
            .WithMany(p => p.Members)
            .HasForeignKey(up => up.ProjectId)
            .OnDelete(DeleteBehavior.Cascade);

        // Restrict: SQL Server tillåter inte flera kaskadvägar till samma tabell.
        // Användare tas ändå aldrig bort, de inaktiveras (VG-krav 3).
        builder.Entity<Project>()
            .HasOne(p => p.Creator)
            .WithMany(u => u.CreatedProjects)
            .HasForeignKey(p => p.CreatorId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Message>()
            .HasOne(m => m.Receiver)
            .WithMany(u => u.ReceivedMessages)
            .HasForeignKey(m => m.ReceiverId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<Message>()
            .HasOne(m => m.Sender)
            .WithMany(u => u.SentMessages)
            .HasForeignKey(m => m.SenderId)
            .OnDelete(DeleteBehavior.Restrict);

        // Index för sökningar på namn och kompetens.
        builder.Entity<ApplicationUser>()
            .HasIndex(u => new { u.LastName, u.FirstName });

        builder.Entity<Skill>()
            .HasIndex(s => s.Name);
    }
}
