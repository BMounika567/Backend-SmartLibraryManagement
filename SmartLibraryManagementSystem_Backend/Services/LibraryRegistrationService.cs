using BCrypt.Net;
using SmartLibraryManagementSystem_Backend.DTOs.LibraryRegistration;
using SmartLibraryManagementSystem_Backend.Interfaces.RepositoryInterface;
using SmartLibraryManagementSystem_Backend.Interfaces.ServiceInterface;
using SmartLibraryManagementSystem_Backend.Models;
using SmartLibraryManagementSystem_Backend.Data;
using AutoMapper;
namespace SmartLibraryManagementSystem_Backend.Services
{
    public class LibraryRegistrationService : ILibraryRegistrationService
    {
        private readonly ILibraryRegistrationRepository _registrationRepository;
        private readonly ILibraryRepository _libraryRepository;
        private readonly IUserRepository _userRepository;
        private readonly ContextClass _context;
        private readonly IMapper _mapper;
        public LibraryRegistrationService(
            ILibraryRegistrationRepository registrationRepository,
            ILibraryRepository libraryRepository,
            IUserRepository userRepository,
            ContextClass context,
            IMapper mapper)
        {
            _registrationRepository = registrationRepository;
            _libraryRepository = libraryRepository;
            _userRepository = userRepository;
            _context = context;
            _mapper = mapper;
        }
        public async Task<LibraryRegistrationRequest> SubmitRegistrationAsync(LibraryRegistrationDto dto)
        {
            if (await _libraryRepository.CodeExistsAsync(dto.LibraryCode))
                throw new Exception("Library code already exists");
            if (await _userRepository.EmailExistsAsync(dto.AdminEmail))
                throw new Exception("Admin email already exists");
            var request = new LibraryRegistrationRequest
            {
                LibraryName = dto.LibraryName,
                LibraryCode = dto.LibraryCode,
                Address = dto.Address,
                Phone = dto.Phone,
                AdminName = dto.AdminName,
                AdminEmail = dto.AdminEmail,
                Description = dto.Description,
                LogoUrl = dto.LogoUrl
            };
            request.AdminPassword = BCrypt.Net.BCrypt.HashPassword(dto.AdminPassword);
            request.Status = RequestStatus.Pending;
            return await _registrationRepository.CreateAsync(request);
        }
        public async Task<IEnumerable<LibraryRegistrationResponseDto>> GetPendingRequestsAsync()
        {
            var requests = await _registrationRepository.GetPendingRequestsAsync();
            return _mapper.Map<IEnumerable<LibraryRegistrationResponseDto>>(requests);
        }
        public async Task<LibraryRegistrationResponseDto> ApproveRequestAsync(Guid requestId, Guid approvedBy)
        {
            var request = await _registrationRepository.GetByIdAsync(requestId)
                         ?? throw new Exception("Registration request not found");
            if (request.Status != RequestStatus.Pending)
                throw new Exception("Request has already been processed");
            var library = new Library
            {
                Name = request.LibraryName,
                Code = request.LibraryCode,
                Address = request.Address,
                Phone = request.Phone,
                LogoUrl = request.LogoUrl,
                IsActive = true
            };
            var createdLibrary = await _libraryRepository.CreateAsync(library);
            var defaultSettings = new LibrarySettings
            {
                TenantId = createdLibrary.Id,
                MaxBooksAllowed = 3,
                MaxDaysAllowed = 14,
                FinePerDay = 5,
                MembershipFee = 0
            };
            await _context.LibrarySettings.AddAsync(defaultSettings);
            var adminUser = new User
            {
                Name = request.AdminName,
                Email = request.AdminEmail,
                PasswordHash = request.AdminPassword,
                TenantId = createdLibrary.Id,
                Role = "LibraryAdmin",
                IsApprovedByAdmin = true,
                ApprovedBy = approvedBy,
                ApprovedDate = DateTime.UtcNow,
                LibraryMembershipId = $"ADMIN-{new Random().Next(100000, 999999)}"
            };
            await _userRepository.CreateAsync(adminUser);
            request.Status = RequestStatus.Approved;
            request.ApprovedBy = approvedBy;
            request.ApprovedDate = DateTime.UtcNow;
            var updatedRequest = await _registrationRepository.UpdateAsync(request);
            return _mapper.Map<LibraryRegistrationResponseDto>(updatedRequest);
        }
        public async Task<LibraryRegistrationResponseDto> RejectRequestAsync(Guid requestId, string reason, Guid rejectedBy)
        {
            var request = await _registrationRepository.GetByIdAsync(requestId)
                         ?? throw new Exception("Registration request not found");
            if (request.Status != RequestStatus.Pending)
                throw new Exception("Request has already been processed");
            request.Status = RequestStatus.Rejected;
            request.RejectionReason = reason;
            request.ApprovedBy = rejectedBy;
            request.ApprovedDate = DateTime.UtcNow;
            var updatedRequest = await _registrationRepository.UpdateAsync(request);
            return _mapper.Map<LibraryRegistrationResponseDto>(updatedRequest);
        }
        public async Task<IEnumerable<LibraryRegistrationResponseDto>> GetAllAsync()
        {
            var requests = await _registrationRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<LibraryRegistrationResponseDto>>(requests);
        }
        public async Task<LibraryRegistrationResponseDto> GetByIdAsync(Guid id)
        {
            var request = await _registrationRepository.GetByIdAsync(id)
                         ?? throw new Exception("Registration request not found");
            return _mapper.Map<LibraryRegistrationResponseDto>(request);
        }
        public async Task<bool> DeleteAsync(Guid id)
        {
            var request = await _registrationRepository.GetByIdAsync(id);
            if (request == null) return false;
            await _registrationRepository.DeleteAsync(id);
            return true;
        }
    }
}