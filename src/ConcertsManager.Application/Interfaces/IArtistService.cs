using ConcertsManager.Application.DTOs;

namespace ConcertsManager.Application.Interfaces;

public interface IArtistService
{
    Task<IEnumerable<ArtistDto>> GetAllAsync();
    Task<ArtistDto> AddAsync(ArtistDto artist);
}
