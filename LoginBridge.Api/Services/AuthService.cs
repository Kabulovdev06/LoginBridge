using Google.Apis.Auth;
using LoginBridge.Api.Dtos;
using LoginBridge.Api.Entities;
using LoginBridge.Api.Persistense;
using Microsoft.EntityFrameworkCore;

namespace LoginBridge.Api.Services
{
    public class AuthService : IAuthService
    {
        private readonly AppDbContext _context;
        private readonly ITokenService _tokenService;

        public AuthService(AppDbContext context, ITokenService tokenService)
        {
            _context = context;
            _tokenService = tokenService;
        }

        public async Task<LoginResponseDto> GoogleLoginAsync(GoogleAuthDto dto)
        {
            var payload = await GoogleJsonWebSignature.ValidateAsync(dto.IdToken, new GoogleJsonWebSignature.ValidationSettings());

            var user = await _context.Users
                .Include(u => u.LoginProviders)
                .FirstOrDefaultAsync(u => u.LoginProviders.Any(p => p.ProviderName == "google" && p.ProviderUserId == payload.Subject));

            if (user == null)
            {
                await GoogleRegisterAsync(dto);
                user = await _context.Users
                    .Include(u => u.LoginProviders)
                    .FirstOrDefaultAsync(u => u.LoginProviders.Any(p => p.ProviderName == "google" && p.ProviderUserId == payload.Subject));
            }

            var userTokenDto = new UserTokenDto
            {
                UserId = user.UserId,
                UserName = user.UserName,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                Role = user.Role
            };

            var token = _tokenService.GenerateToken(userTokenDto);

            return new LoginResponseDto
            {
                AccessToken = token
            };
        }

        public async Task<long> GoogleRegisterAsync(GoogleAuthDto dto)
        {
            var payload = await GoogleJsonWebSignature.ValidateAsync(dto.IdToken, new GoogleJsonWebSignature.ValidationSettings());

            var user = await _context.Users
                .Include(u => u.LoginProviders)
                .FirstOrDefaultAsync(u => u.LoginProviders.Any(p => p.ProviderName == "google" && p.ProviderUserId == payload.Subject));

            if (user != null)
            {
                return user.UserId;
            }

            user = new User
            {
                UserName = payload.Email.Split('@')[0],
                FirstName = payload.GivenName,
                LastName = payload.FamilyName,
                Email = payload.Email,
                EmailConfirmed = payload.EmailVerified,
                Role = UserRole.User,
                CreatedAt = DateTime.UtcNow,
                LoginProviders = new List<LoginProvider>
            {
                new LoginProvider
                {
                    ProviderName = "google",
                    ProviderUserId = payload.Subject
                }
            }
            };

            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();
            return user.UserId;
        }

        public async Task<LoginResponseDto> LoginUserAsync(LoginDto userLoginDto)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == userLoginDto.EmailOrUserName || u.UserName == userLoginDto.EmailOrUserName);

            if (user == null || !PasswordHasher.Verify(userLoginDto.Password, user.PasswordHash, user.Salt))
            {
                throw new Exception("UserName or password incorrect");
            }

            var userTokenDto = new UserTokenDto
            {
                UserId = user.UserId,
                UserName = user.UserName,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                Role = user.Role
            };

            var token = _tokenService.GenerateToken(userTokenDto);

            return new LoginResponseDto
            {
                AccessToken = token
            };
        }

        public async Task<long> SignUpUserAsync(RegisterDto userCreateDto)
        {
            var existingUser = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == userCreateDto.Email || u.UserName == userCreateDto.UserName);

            if (existingUser != null)
            {
                throw new Exception("User with this email or username already exists");
            }

            var tupleFromHasher = PasswordHasher.Hasher(userCreateDto.Password);
            var user = new User
            {
                FirstName = userCreateDto.FirstName,
                LastName = userCreateDto.LastName,
                UserName = userCreateDto.UserName,
                Email = userCreateDto.Email,
                PasswordHash = tupleFromHasher.Hash,
                Salt = tupleFromHasher.Salt,
                Role = UserRole.User,
                CreatedAt = DateTime.UtcNow,
                LoginProviders = new List<LoginProvider>()
            };

            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();
            return user.UserId;
        }
    }
}
