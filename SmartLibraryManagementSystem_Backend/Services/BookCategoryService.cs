using AutoMapper;
using SmartLibraryManagementSystem_Backend.DTOs.BookCategory;
using SmartLibraryManagementSystem_Backend.Interfaces.RepositoryInterface;
using SmartLibraryManagementSystem_Backend.Interfaces.ServiceInterface;
using SmartLibraryManagementSystem_Backend.Models;
namespace SmartLibraryManagementSystem_Backend.Services
{
    public class BookCategoryService : IBookCategoryService
    {
        private readonly IBookCategoryRepository _repo;
        private readonly IMapper _mapper;
        public BookCategoryService(IBookCategoryRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }
        public async Task<IEnumerable<BookCategoryDto>> GetAllAsync()
        {
            var categories = await _repo.GetAllAsync();
            return _mapper.Map<IEnumerable<BookCategoryDto>>(categories);
        }
        public async Task<IEnumerable<BookCategoryDto>> GetAllAsync(Guid tenantId)
        {
            var categories = await _repo.GetAllAsync(tenantId);
            return _mapper.Map<IEnumerable<BookCategoryDto>>(categories);
        }
        public async Task<BookCategoryDto> GetByIdAsync(Guid id)
        {
            var category = await _repo.GetByIdAsync(id)
                ?? throw new Exception("Category not found");
            return _mapper.Map<BookCategoryDto>(category);
        }
        public async Task<BookCategoryDto> CreateAsync(CreateBookCategoryDto dto)
        {
            var category = _mapper.Map<BookCategory>(dto);
            var created = await _repo.CreateAsync(category);
            return _mapper.Map<BookCategoryDto>(created);
        }
        public async Task<BookCategoryDto> CreateAsync(CreateBookCategoryDto dto, Guid tenantId)
        {
            if (await _repo.NameExistsAsync(dto.Name, tenantId))
                throw new Exception("Category name already exists");
            var category = _mapper.Map<BookCategory>(dto);
            category.TenantId = tenantId;
            category.CreatedDate = DateTime.UtcNow;
            var created = await _repo.CreateAsync(category);
            return _mapper.Map<BookCategoryDto>(created);
        }
        public async Task<BookCategoryDto> UpdateAsync(UpdateBookCategoryDto dto)
        {
            var existing = await _repo.GetByIdAsync(dto.Id)
                ?? throw new Exception("Category not found");
            _mapper.Map(dto, existing);
            var updated = await _repo.UpdateAsync(existing);
            return _mapper.Map<BookCategoryDto>(updated);
        }
        public async Task<bool> DeleteAsync(Guid id)
        {
            return await _repo.DeleteAsync(id);
        }
        public async Task<IEnumerable<object>> GetBooksAsync(Guid categoryId, Guid tenantId)
        {
            return await _repo.GetBooksAsync(categoryId, tenantId);
        }
    }
}