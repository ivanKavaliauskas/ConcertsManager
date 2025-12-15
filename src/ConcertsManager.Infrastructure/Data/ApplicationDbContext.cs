using ConcertsManager.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ConcertsManager.Infrastructure.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<Artist> Artists { get; set; }
}
