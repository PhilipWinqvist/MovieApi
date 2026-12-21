using Microsoft.AspNetCore.JsonPatch;
using MovieCore.DTOs;

namespace MovieContracts
{
    public interface IMovieService
    {
        Task<PagedResult<MovieDto>> GetMoviesAsync(string? genre, int? year, string? actor, PagingParameters paging);
        Task<MovieDto> GetMovieAsync(int id);
        Task<MovieDetailDto> GetMovieWithActorsAsync(int id);
        Task<MovieDetailDto> GetMovieDetailsAsync(int id);
        Task<MovieDto> CreateMovieAsync(MovieCreateDto dto);
        Task UpdateMovieAsync(int id, MovieUpdateDto dto);
        Task PatchMovieAsync(int id, JsonPatchDocument<MoviePatchDto> patchDoc);
        Task DeleteMovieAsync(int id);
    }
}