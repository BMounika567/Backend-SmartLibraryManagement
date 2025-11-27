using SmartLibraryManagementSystem_Backend.DTOs;
using SmartLibraryManagementSystem_Backend.Interfaces.RepositoryInterface;
using SmartLibraryManagementSystem_Backend.Interfaces.ServiceInterface;
using SmartLibraryManagementSystem_Backend.Models;
namespace SmartLibraryManagementSystem_Backend.Services
{
    public class LibraryService : ILibraryService
    {
        private readonly ILibraryRepository _libraryRepository;
        public LibraryService(ILibraryRepository libraryRepository)
        {
            _libraryRepository = libraryRepository;
        }
        public async Task<LibraryDto?> GetByIdAsync(Guid id)
        {
            var library = await _libraryRepository.GetByIdAsync(id);
            if (library == null) return null;
            return await MapToDto(library);
        }
        public async Task<IEnumerable<LibraryDto>> GetAllAsync()
        {
            var libraries = await _libraryRepository.GetAllAsync();
            var libraryDtos = new List<LibraryDto>();
            foreach (var library in libraries)
            {
                libraryDtos.Add(await MapToDto(library));
            }
            return libraryDtos;
        }
        public async Task<LibraryDto> CreateAsync(CreateLibraryDto dto)
        {
            if (await _libraryRepository.CodeExistsAsync(dto.Code))
                throw new Exception("Library code already exists");
            var library = new Library
            {
                Name = dto.Name,
                Code = dto.Code,
                Address = dto.Address,
                Phone = dto.Phone,
                LogoUrl = dto.LogoUrl,
                IsActive = true
            };
            var createdLibrary = await _libraryRepository.CreateAsync(library);
            return await MapToDto(createdLibrary);
        }
        public async Task<LibraryDto> UpdateAsync(Guid id, UpdateLibraryDto dto)
        {
            var library = await _libraryRepository.GetByIdAsync(id)
                         ?? throw new Exception("Library not found");
            library.Name = dto.Name;
            library.Address = dto.Address;
            library.Phone = dto.Phone;
            library.LogoUrl = dto.LogoUrl;
            library.IsActive = dto.IsActive;
            var updatedLibrary = await _libraryRepository.UpdateAsync(library);
            return await MapToDto(updatedLibrary);
        }
        public async Task<bool> DeleteAsync(Guid id)
        {
            return await _libraryRepository.DeleteAsync(id);
        }
        private async Task<LibraryDto> MapToDto(Library library)
        {
            return new LibraryDto
            {
                Id = library.Id,
                Name = library.Name,
                Code = library.Code,
                Address = library.Address,
                Phone = library.Phone,
                LogoUrl = library.LogoUrl,
                IsActive = library.IsActive,
                CreatedDate = library.CreatedDate,
                TotalUsers = await _libraryRepository.GetUserCountAsync(library.Id),
                TotalBooks = await _libraryRepository.GetBookCountAsync(library.Id)
            };
        }
    }
}
