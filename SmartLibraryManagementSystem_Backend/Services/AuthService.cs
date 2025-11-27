using BCrypt.Net;
using SmartLibraryManagementSystem_Backend.DTOs.Auth;
using SmartLibraryManagementSystem_Backend.Interfaces;
using SmartLibraryManagementSystem_Backend.Interfaces.RepositoryInterface;
using SmartLibraryManagementSystem_Backend.Models;
using AutoMapper;
namespace SmartLibraryManagementSystem_Backend.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IJwtService _jwtService;
        private readonly IConfiguration _config;
        private readonly IMapper _mapper;
        public AuthService(IUserRepository userRepository, IJwtService jwtService, IConfiguration config, IMapper mapper)
        {
            _userRepository = userRepository;
            _jwtService = jwtService;
            _config = config;
            _mapper = mapper;
        }
        public async Task<AuthResponseDto> RegisterAsync(RegisterDto dto)
        {
            if (await _userRepository.EmailExistsAsync(dto.Email))
                throw new Exception("Email already exists");
            var library = await _userRepository.GetLibraryByCodeAsync(dto.LibraryCode)
                         ?? throw new Exception($"No library found with code '{dto.LibraryCode}'. Please check the library code.");
            var user = _mapper.Map<User>(dto);
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);
            user.TenantId = library.Id;
            user.Role = "Member";
            user.IsApprovedByAdmin = false;
            user.LibraryMembershipId = $"LIB-{new Random().Next(100000, 999999)}";
            var createdUser = await _userRepository.CreateAsync(user);
            var response = _mapper.Map<AuthResponseDto>(createdUser);
            response.UserId = createdUser.Id;
            response.IsApproved = createdUser.IsApprovedByAdmin;
            return response;
        }
        public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
        {
            var superAdmin = await _userRepository.GetByEmailAsync(dto.Email);
            if (superAdmin != null && superAdmin.Role == "SuperAdmin")
            {
                bool superAdminPasswordValid = false;
                try
                {
                    superAdminPasswordValid = BCrypt.Net.BCrypt.Verify(dto.Password, superAdmin.PasswordHash);
                }
                catch (Exception)
                {
                    try
                    {
                        superAdminPasswordValid = BCrypt.Net.BCrypt.EnhancedVerify(dto.Password, superAdmin.PasswordHash);
                    }
                    catch
                    {
                        throw new Exception("Invalid email or password");
                    }
                }
                if (!superAdminPasswordValid)
                    throw new Exception("Invalid email or password");
                var superAdminToken = _jwtService.GenerateToken(superAdmin);
                var superAdminRefreshToken = _jwtService.GenerateRefreshToken();
                await _jwtService.SaveRefreshTokenAsync(superAdmin.Id, superAdminRefreshToken);
                var superAdminExpiryMinutes = Convert.ToDouble(_config["Jwt:ExpiryInMinutes"]);
                var superAdminResponse = _mapper.Map<AuthResponseDto>(superAdmin);
                superAdminResponse.UserId = superAdmin.Id;
                superAdminResponse.Token = superAdminToken;
                superAdminResponse.RefreshToken = superAdminRefreshToken;
                superAdminResponse.ExpiresAt = DateTime.UtcNow.AddMinutes(superAdminExpiryMinutes);
                superAdminResponse.IsApproved = true;
                return superAdminResponse;
            }
            var library = await _userRepository.GetLibraryByCodeAsync(dto.LibraryCode)
                         ?? throw new Exception($"No library found with code '{dto.LibraryCode}'.");
            var user = await _userRepository.GetByEmailAndLibraryAsync(dto.Email, library.Id)
                       ?? throw new Exception("Invalid email, password, or library code");
            bool isValidPassword = false;
            try
            {
                isValidPassword = BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash);
            }
            catch (Exception)
            {
                try
                {
                    isValidPassword = BCrypt.Net.BCrypt.EnhancedVerify(dto.Password, user.PasswordHash);
                }
                catch
                {
                    throw new Exception("Invalid email or password");
                }
            }
            if (!isValidPassword)
                throw new Exception("Invalid email or password");
            if (!user.IsApprovedByAdmin)
                throw new Exception("Account not approved by admin");
            var token = _jwtService.GenerateToken(user);
            var refreshToken = _jwtService.GenerateRefreshToken();
            await _jwtService.SaveRefreshTokenAsync(user.Id, refreshToken);
            var expiryMinutes = Convert.ToDouble(_config["Jwt:ExpiryInMinutes"]);
            var response = _mapper.Map<AuthResponseDto>(user);
            response.UserId = user.Id;
            response.Token = token;
            response.RefreshToken = refreshToken;
            response.ExpiresAt = DateTime.UtcNow.AddMinutes(expiryMinutes);
            response.IsApproved = user.IsApprovedByAdmin;
            return response;
        }
        public async Task<AuthResponseDto> RefreshTokenAsync(string refreshToken)
        {
            var storedToken = await _jwtService.GetRefreshTokenAsync(refreshToken)
                             ?? throw new Exception("Invalid refresh token");
            var user = storedToken.User;
            if (!user.IsApprovedByAdmin)
                throw new Exception("Account not approved by admin");
            await _jwtService.RevokeRefreshTokenAsync(refreshToken);
            var newToken = _jwtService.GenerateToken(user);
            var newRefreshToken = _jwtService.GenerateRefreshToken();
            await _jwtService.SaveRefreshTokenAsync(user.Id, newRefreshToken);
            var expiryMinutes = Convert.ToDouble(_config["Jwt:ExpiryInMinutes"]);
            var response = _mapper.Map<AuthResponseDto>(user);
            response.UserId = user.Id;
            response.Token = newToken;
            response.RefreshToken = newRefreshToken;
            response.ExpiresAt = DateTime.UtcNow.AddMinutes(expiryMinutes);
            response.IsApproved = user.IsApprovedByAdmin;
            return response;
        }
        public async Task LogoutAsync(string refreshToken)
        {
            await _jwtService.RevokeRefreshTokenAsync(refreshToken);
        }
    }
}
