using MovieCore.DTOs;

namespace MovieContracts
{
    public interface IActorService
    {
        Task<PagedResult<ActorDto>> GetActorsAsync(PagingParameters paging);
        Task<ActorDto> GetActorAsync(int id);
        Task<ActorDto> CreateActorAsync(ActorCreateDto dto);
        Task UpdateActorAsync(int id, ActorUpdateDto dto);
        Task AddActorToMovieAsync(int movieId, int actorId);
    }
}