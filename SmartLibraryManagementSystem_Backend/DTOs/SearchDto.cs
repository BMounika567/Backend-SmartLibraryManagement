namespace SmartLibraryManagementSystem_Backend.DTOs
{
    public class AdvancedSearchDto
    {
        public string? Query { get; set; }
        public List<Guid>? CategoryIds { get; set; }
        public string? Availability { get; set; }
        public int? MinRating { get; set; }
        public int? MaxRating { get; set; }
        public int? PublishYearFrom { get; set; }
        public int? PublishYearTo { get; set; }
        public string? Language { get; set; }
        public string? Publisher { get; set; }
        public string? Condition { get; set; }
        public string? Floor { get; set; }
        public string? Section { get; set; }
        public int? MinCopies { get; set; }
        public int? MinPageCount { get; set; }
        public int? MaxPageCount { get; set; }
        public List<string>? Tags { get; set; }
        public string? SortBy { get; set; }
        public string? SortOrder { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 20;
    }
    public class SearchResultDto
    {
        public List<BookSearchResultDto> Books { get; set; } = new();
        public SearchMetadataDto Metadata { get; set; } = new();
        public SearchFacetsDto Facets { get; set; } = new();
    }
    public class BookSearchResultDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public string ISBN { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string Category { get; set; } = string.Empty;
        public string? CoverImageUrl { get; set; }
        public int PublishYear { get; set; }
        public int TotalCopies { get; set; }
        public int AvailableCopies { get; set; }
        public string Publisher { get; set; } = string.Empty;
        public string Language { get; set; } = string.Empty;
        public int? PageCount { get; set; }
        public double AverageRating { get; set; }
        public int ReviewCount { get; set; }
        public int IssueCount { get; set; }
        public bool IsAvailable { get; set; }
        public string Location { get; set; } = string.Empty;
        public List<string> Tags { get; set; } = new();
        public double RelevanceScore { get; set; }
    }
    public class SearchMetadataDto
    {
        public int TotalResults { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalPages { get; set; }
        public bool HasNextPage { get; set; }
        public bool HasPreviousPage { get; set; }
        public string Query { get; set; } = string.Empty;
        public TimeSpan SearchTime { get; set; }
    }
    public class SearchFacetsDto
    {
        public List<FacetDto> Categories { get; set; } = new();
        public List<FacetDto> Languages { get; set; } = new();
        public List<FacetDto> Publishers { get; set; } = new();
        public List<FacetDto> PublishYears { get; set; } = new();
        public List<FacetDto> Ratings { get; set; } = new();
        public List<FacetDto> Availability { get; set; } = new();
    }
    public class FacetDto
    {
        public string Name { get; set; } = string.Empty;
        public string Value { get; set; } = string.Empty;
        public int Count { get; set; }
    }
    public class AutocompleteDto
    {
        public string Text { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public int Count { get; set; }
    }
    public class SearchFiltersDto
    {
        public List<CategoryFilterDto> Categories { get; set; } = new();
        public List<string> Languages { get; set; } = new();
        public List<string> Publishers { get; set; } = new();
        public List<string> Conditions { get; set; } = new();
        public List<string> Floors { get; set; } = new();
        public List<string> Sections { get; set; } = new();
        public List<string> Tags { get; set; } = new();
        public int MinPublishYear { get; set; }
        public int MaxPublishYear { get; set; }
    }
    public class CategoryFilterDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int BookCount { get; set; }
    }
    public class SaveSearchDto
    {
        public Guid UserId { get; set; }
        public string SearchName { get; set; } = string.Empty;
        public AdvancedSearchDto SearchCriteria { get; set; } = new();
    }
    public class PopularSearchDto
    {
        public string Query { get; set; } = string.Empty;
        public int SearchCount { get; set; }
        public DateTime LastSearched { get; set; }
    }
    public class SavedSearchDto
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public string SearchName { get; set; } = string.Empty;
        public string SearchCriteria { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }
        public int ResultCount { get; set; }
        public string UserName { get; set; } = string.Empty;
    }
    public class UserSearchHistoryDto
    {
        public string Query { get; set; } = string.Empty;
        public int ResultCount { get; set; }
        public DateTime SearchDate { get; set; }
    }
}