using MovieContracts;
using MovieCore.DomainContracts;
using MovieCore.DTOs;
using MovieCore.Exceptions;
using MovieCore.Models;

namespace MovieServices
{
    public class MovieService : IMovieService
    {
        private readonly IUnitOfWork _uow;

        public MovieService(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<PagedResult<MovieDto>> GetMoviesAsync(string? genre, int? year, string? actor, PagingParameters paging)
        {
            var (movies, totalItems) = await _uow.Movies.GetAllAsync(genre, year, actor, paging.Page, paging.PageSize);
            var data = movies.Select(ToDto).ToList();

            return PagedResult<MovieDto>.Create(data, totalItems, paging.Page, paging.PageSize);
        }

        public async Task<MovieDto> GetMovieAsync(int id)
        {
            var movie = await _uow.Movies.GetAsync(id)
                ?? throw new NotFoundException($"Filmen med id {id} finns inte.");

            return ToDto(movie);
        }

        public async Task<MovieDetailDto> GetMovieWithActorsAsync(int id)
        {
            var movie = await _uow.Movies.GetAsync(id, includeAll: true)
                ?? throw new NotFoundException($"Filmen med id {id} finns inte.");

            return new MovieDetailDto
            {
                Id = movie.Id,
                Title = movie.Title,
                Year = movie.Year,
                Genre = movie.Genre.Name,
                Duration = movie.Duration,
                Actors = movie.Actors.Select(ToActorDto).ToList()
            };
        }

        public async Task<MovieDetailDto> GetMovieDetailsAsync(int id)
        {
            var movie = await _uow.Movies.GetAsync(id, includeAll: true)
                ?? throw new NotFoundException($"Filmen med id {id} finns inte.");

            return new MovieDetailDto
            {
                Id = movie.Id,
                Title = movie.Title,
                Year = movie.Year,
                Genre = movie.Genre.Name,
                Duration = movie.Duration,
                Details = movie.Details == null ? null : new MovieDetailsDto
                {
                    Synopsis = movie.Details.Synopsis,
                    Language = movie.Details.Language,
                    Budget = movie.Details.Budget
                },
                Reviews = movie.Reviews.Select(r => new ReviewDto
                {
                    Id = r.Id,
                    ReviewerName = r.ReviewerName,
                    Comment = r.Comment,
                    Rating = r.Rating
                }).ToList(),
                Actors = movie.Actors.Select(ToActorDto).ToList()
            };
        }

        public async Task<MovieDto> CreateMovieAsync(MovieCreateDto dto)
        {
            var genre = await _uow.Genres.GetByNameAsync(dto.Genre)
                ?? throw new BadRequestException($"Genren '{dto.Genre}' finns inte. Skapa filmen med en befintlig genre.");

            var movie = new Movie
            {
                Title = dto.Title,
                Year = dto.Year,
                Duration = dto.Duration,
                Genre = genre,
                Details = new MovieDetails
                {
                    Synopsis = dto.Synopsis,
                    Language = dto.Language,
                    Budget = dto.Budget
                }
            };

            _uow.Movies.Add(movie);
            await _uow.CompleteAsync();

            return ToDto(movie);
        }

        public async Task UpdateMovieAsync(int id, MovieUpdateDto dto)
        {
            var movie = await _uow.Movies.GetAsync(id, includeAll: true)
                ?? throw new NotFoundException($"Filmen med id {id} finns inte.");

            var genre = await _uow.Genres.GetByNameAsync(dto.Genre)
                ?? throw new BadRequestException($"Genren '{dto.Genre}' finns inte.");

            movie.Title = dto.Title;
            movie.Year = dto.Year;
            movie.Duration = dto.Duration;
            movie.Genre = genre;
            movie.GenreId = genre.Id;

            movie.Details ??= new MovieDetails();
            movie.Details.Synopsis = dto.Synopsis;
            movie.Details.Language = dto.Language;
            movie.Details.Budget = dto.Budget;

            await _uow.CompleteAsync();
        }

        public async Task DeleteMovieAsync(int id)
        {
            var movie = await _uow.Movies.GetAsync(id)
                ?? throw new NotFoundException($"Filmen med id {id} finns inte.");

            _uow.Movies.Remove(movie);
            await _uow.CompleteAsync();
        }

        private static MovieDto ToDto(Movie m) => new()
        {
            Id = m.Id,
            Title = m.Title,
            Year = m.Year,
            Genre = m.Genre.Name,
            Duration = m.Duration
        };

        private static ActorDto ToActorDto(Actor a) => new()
        {
            Id = a.Id,
            Name = a.Name,
            BirthYear = a.BirthYear
        };
    }
}