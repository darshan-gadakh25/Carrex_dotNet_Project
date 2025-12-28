using CareerX_dotnet.Model;
using Microsoft.EntityFrameworkCore;

namespace CareerX_dotnet.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions options) : base(options)
    {

    }

    public DbSet<Users> Users { get; set; }
    public DbSet<StudentProfile> StudentProfiles { get; set; }
public DbSet<AssessmentSession> AssessmentSessions { get; set; }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure StudentProfile relationship with Users
        modelBuilder.Entity<StudentProfile>()
            .HasOne(sp => sp.User)
            .WithMany()
            .HasForeignKey(sp => sp.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}