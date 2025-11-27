using Microsoft.EntityFrameworkCore;
using SmartLibraryManagementSystem_Backend.Data;
using SmartLibraryManagementSystem_Backend.DTOs;
using SmartLibraryManagementSystem_Backend.Interfaces.RepositoryInterface;
using SmartLibraryManagementSystem_Backend.Models;
using System.Text.Json;
using System.Diagnostics;
namespace SmartLibraryManagementSystem_Backend.Repositories
{
    public class SearchRepository : ISearchRepository
    {
        private readonly ContextClass _context;
        public SearchRepository(ContextClass context)
        {
            _context = context;
        }
        public async Task<SearchResultDto> AdvancedSearchAsync(AdvancedSearchDto searchDto, string tenantId, Guid userId)
        {
            var stopwatch = Stopwatch.StartNew();
            var tenantGuid = Guid.Parse(tenantId);
            var query = _context.Books
                .Where(b => b.TenantId == tenantGuid && b.IsActive)
                .Include(b => b.Category)
                .Include(b => b.Reviews)
                .AsQueryable();
            if (!string.IsNullOrEmpty(searchDto.Query))
            {
                var searchTerm = searchDto.Query.ToLower();
                query = query.Where(b => 
                    b.Title.ToLower().Contains(searchTerm) ||
                    b.Author.ToLower().Contains(searchTerm) ||
                    b.ISBN.Contains(searchTerm) ||
                    (b.Description != null && b.Description.ToLower().Contains(searchTerm)) ||
                    (b.Publisher != null && b.Publisher.ToLower().Contains(searchTerm))
                );
            }
            if (searchDto.CategoryIds?.Any() == true)
            {
                query = query.Where(b => searchDto.CategoryIds.Contains(b.CategoryId));
            }
            if (!string.IsNullOrEmpty(searchDto.Availability))
            {
                switch (searchDto.Availability.ToLower())
                {
                    case "available":
                        query = query.Where(b => b.AvailableCopies > 0);
                        break;
                    case "issued":
                        query = query.Where(b => b.AvailableCopies < b.TotalCopies);
                        break;
                }
            }
            if (searchDto.PublishYearFrom.HasValue)
                query = query.Where(b => b.PublishYear >= searchDto.PublishYearFrom.Value);
            if (searchDto.PublishYearTo.HasValue)
                query = query.Where(b => b.PublishYear <= searchDto.PublishYearTo.Value);
            if (!string.IsNullOrEmpty(searchDto.Language))
                query = query.Where(b => b.Language == searchDto.Language);
            if (!string.IsNullOrEmpty(searchDto.Publisher))
                query = query.Where(b => b.Publisher == searchDto.Publisher);
            if (searchDto.MinPageCount.HasValue)
                query = query.Where(b => b.PageCount >= searchDto.MinPageCount.Value);
            if (searchDto.MaxPageCount.HasValue)
                query = query.Where(b => b.PageCount <= searchDto.MaxPageCount.Value);
            var totalCount = await query.CountAsync();
            query = ApplySorting(query, searchDto.SortBy, searchDto.SortOrder);
            var books = await query
                .Skip((searchDto.Page - 1) * searchDto.PageSize)
                .Take(searchDto.PageSize)
                .ToListAsync();
            var bookResults = books.Select(b => new BookSearchResultDto
            {
                Id = b.Id,
                Title = b.Title,
                Author = b.Author,
                ISBN = b.ISBN,
                Description = b.Description,
                Category = b.Category?.Name ?? "Uncategorized",
                CoverImageUrl = b.CoverImageUrl,
                PublishYear = b.PublishYear,
                TotalCopies = b.TotalCopies,
                AvailableCopies = b.AvailableCopies,
                Publisher = b.Publisher ?? "",
                Language = b.Language,
                PageCount = b.PageCount,
                AverageRating = b.Reviews.Any() ? Math.Round(b.Reviews.Average(r => r.Rating), 2) : 0,
                ReviewCount = b.Reviews.Count,
                IssueCount = b.IssueCount,
                IsAvailable = b.AvailableCopies > 0,
                Location = $"{b.Floor} - {b.Section} - {b.ShelfNumber}",
                Tags = new List<string>(),
                RelevanceScore = CalculateRelevanceScore(b, searchDto.Query)
            }).ToList();
            stopwatch.Stop();
            return new SearchResultDto
            {
                Books = bookResults,
                Metadata = new SearchMetadataDto
                {
                    TotalResults = totalCount,
                    Page = searchDto.Page,
                    PageSize = searchDto.PageSize,
                    TotalPages = (int)Math.Ceiling((double)totalCount / searchDto.PageSize),
                    HasNextPage = searchDto.Page * searchDto.PageSize < totalCount,
                    HasPreviousPage = searchDto.Page > 1,
                    Query = searchDto.Query ?? "",
                    SearchTime = stopwatch.Elapsed
                },
                Facets = await GetSearchFacetsAsync(tenantId, searchDto)
            };
        }
        public async Task<IEnumerable<AutocompleteDto>> GetAutocompleteAsync(string query, string tenantId, int limit = 10)
        {
            var tenantGuid = Guid.Parse(tenantId);
            var searchTerm = query.ToLower();
            var suggestions = new List<AutocompleteDto>();
            var titles = await _context.Books
                .Where(b => b.TenantId == tenantGuid && b.Title.ToLower().Contains(searchTerm))
                .Select(b => new AutocompleteDto { Text = b.Title, Type = "Title", Count = 1 })
                .Take(limit / 2)
                .ToListAsync();
            var authors = await _context.Books
                .Where(b => b.TenantId == tenantGuid && b.Author.ToLower().Contains(searchTerm))
                .GroupBy(b => b.Author)
                .Select(g => new AutocompleteDto { Text = g.Key, Type = "Author", Count = g.Count() })
                .Take(limit / 2)
                .ToListAsync();
            suggestions.AddRange(titles);
            suggestions.AddRange(authors);
            return suggestions.Take(limit);
        }
        public async Task<SearchFiltersDto> GetSearchFiltersAsync(string tenantId)
        {
            var tenantGuid = Guid.Parse(tenantId);
            var categories = await _context.BookCategories
                .Where(c => c.TenantId == tenantGuid)
                .Select(c => new CategoryFilterDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    BookCount = c.Books.Count
                })
                .ToListAsync();
            var languages = await _context.Books
                .Where(b => b.TenantId == tenantGuid && !string.IsNullOrEmpty(b.Language))
                .Select(b => b.Language)
                .Distinct()
                .ToListAsync();
            var publishers = await _context.Books
                .Where(b => b.TenantId == tenantGuid && !string.IsNullOrEmpty(b.Publisher))
                .Select(b => b.Publisher)
                .Distinct()
                .ToListAsync();
            var years = await _context.Books
                .Where(b => b.TenantId == tenantGuid)
                .Select(b => b.PublishYear)
                .ToListAsync();
            return new SearchFiltersDto
            {
                Categories = categories,
                Languages = languages,
                Publishers = publishers,
                Conditions = new List<string> { "New", "Good", "Fair", "Poor" },
                Floors = new List<string> { "1", "2", "3" },
                Sections = new List<string> { "Fiction", "Non-Fiction", "Reference", "Periodicals" },
                MinPublishYear = years.Any() ? years.Min() : DateTime.Now.Year - 100,
                MaxPublishYear = years.Any() ? years.Max() : DateTime.Now.Year
            };
        }
        public async Task<IEnumerable<PopularSearchDto>> GetPopularSearchesAsync(string tenantId, int limit = 10)
        {
            return new List<PopularSearchDto>();
        }
        public async Task<IEnumerable<BookSearchResultDto>> GetSimilarBooksAsync(Guid bookId, string tenantId, int limit = 5)
        {
            var tenantGuid = Guid.Parse(tenantId);
            var book = await _context.Books
                .Include(b => b.Category)
                .FirstOrDefaultAsync(b => b.Id == bookId && b.TenantId == tenantGuid);
            if (book == null) return new List<BookSearchResultDto>();
            var similarBooks = await _context.Books
                .Where(b => b.TenantId == tenantGuid && 
                           b.Id != bookId && 
                           (b.CategoryId == book.CategoryId || b.Author == book.Author))
                .Include(b => b.Category)
                .Include(b => b.Reviews)
                .Take(limit)
                .ToListAsync();
            return similarBooks.Select(b => new BookSearchResultDto
            {
                Id = b.Id,
                Title = b.Title,
                Author = b.Author,
                Category = b.Category?.Name ?? "Uncategorized",
                CoverImageUrl = b.CoverImageUrl,
                AverageRating = b.Reviews.Any() ? Math.Round(b.Reviews.Average(r => r.Rating), 2) : 0,
                ReviewCount = b.Reviews.Count,
                IsAvailable = b.AvailableCopies > 0
            });
        }
        public async Task<IEnumerable<BookSearchResultDto>> GetNewArrivalsAsync(string tenantId, int days = 30, int limit = 20)
        {
            var tenantGuid = Guid.Parse(tenantId);
            var cutoffDate = DateTime.UtcNow.AddDays(-days);
            var newBooks = await _context.Books
                .Where(b => b.TenantId == tenantGuid && b.CreatedDate >= cutoffDate)
                .Include(b => b.Category)
                .Include(b => b.Reviews)
                .OrderByDescending(b => b.CreatedDate)
                .Take(limit)
                .ToListAsync();
            return newBooks.Select(b => new BookSearchResultDto
            {
                Id = b.Id,
                Title = b.Title,
                Author = b.Author,
                Category = b.Category?.Name ?? "Uncategorized",
                CoverImageUrl = b.CoverImageUrl,
                PublishYear = b.PublishYear,
                AverageRating = b.Reviews.Any() ? Math.Round(b.Reviews.Average(r => r.Rating), 2) : 0,
                ReviewCount = b.Reviews.Count,
                IsAvailable = b.AvailableCopies > 0
            });
        }
        public async Task<IEnumerable<BookSearchResultDto>> GetTrendingBooksAsync(string tenantId, int limit = 10)
        {
            var tenantGuid = Guid.Parse(tenantId);
            var trendingBooks = await _context.Books
                .Where(b => b.TenantId == tenantGuid)
                .Include(b => b.Category)
                .Include(b => b.Reviews)
                .OrderByDescending(b => b.IssueCount)
                .ThenByDescending(b => b.Reviews.Count)
                .Take(limit)
                .ToListAsync();
            return trendingBooks.Select(b => new BookSearchResultDto
            {
                Id = b.Id,
                Title = b.Title,
                Author = b.Author,
                Category = b.Category?.Name ?? "Uncategorized",
                CoverImageUrl = b.CoverImageUrl,
                AverageRating = b.Reviews.Any() ? Math.Round(b.Reviews.Average(r => r.Rating), 2) : 0,
                ReviewCount = b.Reviews.Count,
                IssueCount = b.IssueCount,
                IsAvailable = b.AvailableCopies > 0
            });
        }
        public async Task SaveSearchAsync(SaveSearchDto saveSearchDto, string tenantId)
        {
            await Task.CompletedTask;
        }
        public async Task<IEnumerable<SavedSearchDto>> GetSavedSearchesAsync(Guid userId, string tenantId)
        {
            return new List<SavedSearchDto>();
        }
        public async Task<IEnumerable<UserSearchHistoryDto>> GetUserSearchHistoryAsync(Guid userId, string tenantId)
        {
            return new List<UserSearchHistoryDto>();
        }
        private IQueryable<Book> ApplySorting(IQueryable<Book> query, string? sortBy, string? sortOrder)
        {
            var isDescending = sortOrder?.ToUpper() == "DESC";
            return sortBy?.ToLower() switch
            {
                "popularity" => isDescending ? query.OrderByDescending(b => b.IssueCount) : query.OrderBy(b => b.IssueCount),
                "rating" => isDescending ? query.OrderByDescending(b => b.Reviews.Any() ? b.Reviews.Average(r => r.Rating) : 0) : query.OrderBy(b => b.Reviews.Any() ? b.Reviews.Average(r => r.Rating) : 0),
                "dateadded" => isDescending ? query.OrderByDescending(b => b.CreatedDate) : query.OrderBy(b => b.CreatedDate),
                "alphabetical" => isDescending ? query.OrderByDescending(b => b.Title) : query.OrderBy(b => b.Title),
                "availability" => isDescending ? query.OrderByDescending(b => b.AvailableCopies) : query.OrderBy(b => b.AvailableCopies),
                _ => query.OrderByDescending(b => b.IssueCount)
            };
        }
        private double CalculateRelevanceScore(Book book, string? query)
        {
            if (string.IsNullOrEmpty(query)) return 1.0;
            var score = 0.0;
            var searchTerm = query.ToLower();
            if (book.Title.ToLower().Contains(searchTerm)) score += 3.0;
            if (book.Author.ToLower().Contains(searchTerm)) score += 2.0;
            if (book.Description?.ToLower().Contains(searchTerm) == true) score += 1.0;
            return score;
        }
        private async Task<SearchFacetsDto> GetSearchFacetsAsync(string tenantId, AdvancedSearchDto searchDto)
        {
            return new SearchFacetsDto
            {
                Categories = new List<FacetDto>(),
                Languages = new List<FacetDto>(),
                Publishers = new List<FacetDto>(),
                PublishYears = new List<FacetDto>(),
                Ratings = new List<FacetDto>(),
                Availability = new List<FacetDto>()
            };
        }
    }
}