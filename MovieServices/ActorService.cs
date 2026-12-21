using MovieContracts;
using MovieCore.DomainContracts;
using MovieCore.DTOs;
using MovieCore.Exceptions;
using MovieCore.Models;

namespace MovieServices
{
    public class ActorService : IActorService
    {
        private readonly IUnitOfWork _uow;

        public ActorService(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<PagedResult<ActorDto>> GetActorsAsync(PagingParameters paging)
        {
            var (actors, totalItems) = await _uow.Actors.GetAllAsync(paging.Page, paging.PageSize);
            var data = actors.Select(ToDto).ToList();

            return PagedResult<ActorDto>.Create(data, totalItems, paging.Page, paging.PageSize);
        }

        public async Task<ActorDto> GetActorAsync(int id)
        {
            var actor = await _uow.Actors.GetAsync(id)
                ?? throw new NotFoundException($"Skådespelaren med id {id} finns inte.");

            return ToDto(actor);
        }

        public async Task<ActorDto> CreateActorAsync(ActorCreateDto dto)
        {
            var actor = new Actor
            {
                Name = dto.Name,
                BirthYear = dto.BirthYear
            };

            _uow.Actors.Add(actor);
            await _uow.CompleteAsync();

            return ToDto(actor);
        }

        public async Task UpdateActorAsync(int id, ActorUpdateDto dto)
        {
            var actor = await _uow.Actors.GetAsync(id)
                ?? throw new NotFoundException($"Skådespelaren med id {id} finns inte.");

            actor.Name = dto.Name;
            actor.BirthYear = dto.BirthYear;

            await _uow.CompleteAsync();
        }

        public async Task AddActorToMovieAsync(int movieId, int actorId)
        {
            var movie = await _uow.Movies.GetAsync(movieId, includeAll: true)
                ?? throw new NotFoundException($"Filmen med id {movieId} finns inte.");

            var actor = await _uow.Actors.GetAsync(actorId)
                ?? throw new NotFoundException($"Skådespelaren med id {actorId} finns inte.");

            if (movie.Actors.Any(a => a.Id == actorId))
            {
                throw new ConflictException("Skådespelaren är redan kopplad till filmen.");
            }

            if (movie.Genre.Name == "Documentary" && movie.Actors.Count >= 10)
            {
                throw new BadRequestException("En dokumentär får inte ha fler än 10 skådespelare.");
            }

            movie.Actors.Add(actor);
            await _uow.CompleteAsync();
        }

        private static ActorDto ToDto(Actor a) => new()
        {
            Id = a.Id,
            Name = a.Name,
            BirthYear = a.BirthYear
        };
    }
}