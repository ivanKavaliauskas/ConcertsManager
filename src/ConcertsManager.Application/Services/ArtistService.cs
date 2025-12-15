using ConcertsManager.Application.DTOs;
using ConcertsManager.Application.Interfaces;
using ConcertsManager.Domain.Entities;
using ConcertsManager.Infrastructure.Repositories;

namespace ConcertsManager.Application.Services;

public class ArtistService : IArtistService
{
    private readonly IArtistRepository _repository;

    public ArtistService(IArtistRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<ArtistDto>> GetAllAsync()
    {
        var artists = await _repository.GetAllAsync();
        return artists.Select(a => new ArtistDto { Name = a.Name, Genre = a.Genre });
    }

    public async Task<ArtistDto> AddAsync(ArtistDto artist)
    {
        var entity = new Artist { Name = artist.Name, Genre = artist.Genre };
        var result = await _repository.AddAsync(entity);
        return new ArtistDto { Name = result.Name, Genre = result.Genre };
    }
}