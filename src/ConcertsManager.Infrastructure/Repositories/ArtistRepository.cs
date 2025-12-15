using ConcertsManager.Domain.Entities;
using ConcertsManager.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ConcertsManager.Infrastructure.Repositories;

public class ArtistRepository : IArtistRepository
{
    private readonly ApplicationDbContext _context;

    public ArtistRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Artist> AddAsync(Artist artist)
    {
        _context.Artists.Add(artist);
        await _context.SaveChangesAsync();
        return artist;
    }

    public async Task<IEnumerable<Artist>> GetAllAsync()
    {
        return await _context.Artists.ToListAsync();
    }
}
