using Microsoft.AspNetCore.Mvc;
using SmartLibraryManagementSystem_Backend.Interfaces.RepositoryInterface;
using SmartLibraryManagementSystem_Backend.DTOs;
using SmartLibraryManagementSystem_Backend.Controllers.Base;
using Microsoft.AspNetCore.Authorization;
namespace SmartLibraryManagementSystem_Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class SearchController : BaseController
    {
        private readonly ISearchRepository _searchRepository;
        public SearchController(ISearchRepository searchRepository)
        {
            _searchRepository = searchRepository;
        }
        [HttpPost("advanced")]
        public async Task<IActionResult> AdvancedSearch([FromBody] AdvancedSearchDto searchDto)
        {
            var results = await _searchRepository.AdvancedSearchAsync(searchDto, GetTenantId().ToString(), GetUserId());
            return Ok(new { success = true, data = results });
        }
        [HttpGet("autocomplete")]
        public async Task<IActionResult> GetAutocomplete([FromQuery] string query, [FromQuery] int limit = 10)
        {
            var suggestions = await _searchRepository.GetAutocompleteAsync(query, GetTenantId().ToString(), limit);
            return Ok(new { success = true, data = suggestions });
        }
        [HttpGet("filters")]
        public async Task<IActionResult> GetSearchFilters()
        {
            var filters = await _searchRepository.GetSearchFiltersAsync(GetTenantId().ToString());
            return Ok(new { success = true, data = filters });
        }
        [HttpGet("popular-searches")]
        public async Task<IActionResult> GetPopularSearches([FromQuery] int limit = 10)
        {
            var searches = await _searchRepository.GetPopularSearchesAsync(GetTenantId().ToString(), limit);
            return Ok(new { success = true, data = searches });
        }
        [HttpGet("similar/{bookId}")]
        public async Task<IActionResult> GetSimilarBooks(Guid bookId, [FromQuery] int limit = 5)
        {
            var similarBooks = await _searchRepository.GetSimilarBooksAsync(bookId, GetTenantId().ToString(), limit);
            return Ok(new { success = true, data = similarBooks });
        }
        [HttpGet("new-arrivals")]
        public async Task<IActionResult> GetNewArrivals([FromQuery] int days = 30, [FromQuery] int limit = 20)
        {
            var newBooks = await _searchRepository.GetNewArrivalsAsync(GetTenantId().ToString(), days, limit);
            return Ok(new { success = true, data = newBooks });
        }
        [HttpGet("trending")]
        public async Task<IActionResult> GetTrendingBooks([FromQuery] int limit = 10)
        {
            var trendingBooks = await _searchRepository.GetTrendingBooksAsync(GetTenantId().ToString(), limit);
            return Ok(new { success = true, data = trendingBooks });
        }
    }
}