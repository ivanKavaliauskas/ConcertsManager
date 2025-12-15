using ConcertsManager.Domain.Entities;

namespace ConcertsManager.Infrastructure.Repositories
{
    public interface IArtistRepository
    {
        Task<IEnumerable<Artist>> GetAllAsync();
        Task<Artist> AddAsync(Artist artist);
    }
}
