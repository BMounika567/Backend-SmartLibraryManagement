using SmartLibraryManagementSystem_Backend.DTOs;
namespace SmartLibraryManagementSystem_Backend.Interfaces.RepositoryInterface
{
    public interface ISearchRepository
    {
        Task<SearchResultDto> AdvancedSearchAsync(AdvancedSearchDto searchDto, string tenantId, Guid userId);
        Task<IEnumerable<AutocompleteDto>> GetAutocompleteAsync(string query, string tenantId, int limit = 10);
        Task<SearchFiltersDto> GetSearchFiltersAsync(string tenantId);
        Task<IEnumerable<PopularSearchDto>> GetPopularSearchesAsync(string tenantId, int limit = 10);
        Task<IEnumerable<BookSearchResultDto>> GetSimilarBooksAsync(Guid bookId, string tenantId, int limit = 5);
        Task<IEnumerable<BookSearchResultDto>> GetNewArrivalsAsync(string tenantId, int days = 30, int limit = 20);
        Task<IEnumerable<BookSearchResultDto>> GetTrendingBooksAsync(string tenantId, int limit = 10);
        Task SaveSearchAsync(SaveSearchDto saveSearchDto, string tenantId);
        Task<IEnumerable<SavedSearchDto>> GetSavedSearchesAsync(Guid userId, string tenantId);
        Task<IEnumerable<UserSearchHistoryDto>> GetUserSearchHistoryAsync(Guid userId, string tenantId);
    }
}