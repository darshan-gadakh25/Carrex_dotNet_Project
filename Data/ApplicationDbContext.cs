using CareerX_dotnet.Model;
using Microsoft.EntityFrameworkCore;

namespace CareerX_dotnet.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions options) : base(options)
    {

    }

    public DbSet<Users> Users { get; set; }
}