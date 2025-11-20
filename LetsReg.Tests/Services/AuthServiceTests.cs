using LetsReg.Server.Models;
using LetsReg.Server.Models.Auth;
using LetsReg.Server.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;
using FluentAssertions;

namespace LetsReg.Tests.Services
{
    public class AuthServiceTests
    {
        private readonly Mock<UserManager<ApplicationUser>> _userManagerMock;
        private readonly Mock<SignInManager<ApplicationUser>> _signInManagerMock;
        private readonly Mock<ILogger<AuthService>> _loggerMock;
        private readonly JwtSettings _jwtSettings;
        private readonly AuthService _authService;

        public AuthServiceTests()
        {
            var userStoreMock = new Mock<IUserStore<ApplicationUser>>();
            _userManagerMock = new Mock<UserManager<ApplicationUser>>(
                userStoreMock.Object, null, null, null, null, null, null, null, null);

            var contextAccessorMock = new Mock<Microsoft.AspNetCore.Http.IHttpContextAccessor>();
            var claimsFactoryMock = new Mock<IUserClaimsPrincipalFactory<ApplicationUser>>();
            
            _signInManagerMock = new Mock<SignInManager<ApplicationUser>>(
                _userManagerMock.Object,
                contextAccessorMock.Object,
                claimsFactoryMock.Object,
                null, null, null, null);

            _loggerMock = new Mock<ILogger<AuthService>>();

            _jwtSettings = new JwtSettings
            {
                Secret = "YourSuperSecretKeyThatIsAtLeast32CharactersLongForHS256Algorithm",
                Issuer = "TestIssuer",
                Audience = "TestAudience",
                ExpirationInMinutes = 60
            };

            var options = Options.Create(_jwtSettings);

            _authService = new AuthService(
                _userManagerMock.Object,
                _signInManagerMock.Object,
                options,
                _loggerMock.Object
            );
        }

        [Fact]
        public async Task RegisterAsync_WithValidData_ShouldCreateUser()
        {
            // Arrange
            var request = new RegisterRequest
            {
                Email = "test@example.com",
                Password = "Password123!",
                ConfirmPassword = "Password123!",
                FirstName = "John",
                LastName = "Doe"
            };

            _userManagerMock
                .Setup(um => um.FindByEmailAsync(request.Email))
                .ReturnsAsync((ApplicationUser?)null);

            _userManagerMock
                .Setup(um => um.CreateAsync(It.IsAny<ApplicationUser>(), request.Password))
                .ReturnsAsync(IdentityResult.Success);

            _userManagerMock
                .Setup(um => um.AddToRoleAsync(It.IsAny<ApplicationUser>(), "User"))
                .ReturnsAsync(IdentityResult.Success);

            _userManagerMock
                .Setup(um => um.GetRolesAsync(It.IsAny<ApplicationUser>()))
                .ReturnsAsync(new List<string> { "User" });

            // Act
            var result = await _authService.RegisterAsync(request);

            // Assert
            result.Should().NotBeNull();
            result!.Email.Should().Be(request.Email);
            result.Token.Should().NotBeNullOrEmpty();
            result.Roles.Should().Contain("User");
        }

        [Fact]
        public async Task RegisterAsync_WithExistingEmail_ShouldReturnNull()
        {
            // Arrange
            var request = new RegisterRequest
            {
                Email = "existing@example.com",
                Password = "Password123!",
                ConfirmPassword = "Password123!",
                FirstName = "John",
                LastName = "Doe"
            };

            var existingUser = new ApplicationUser { Email = request.Email };

            _userManagerMock
                .Setup(um => um.FindByEmailAsync(request.Email))
                .ReturnsAsync(existingUser);

            // Act
            var result = await _authService.RegisterAsync(request);

            // Assert
            result.Should().BeNull();
            _userManagerMock.Verify(
                um => um.CreateAsync(It.IsAny<ApplicationUser>(), It.IsAny<string>()),
                Times.Never
            );
        }

        [Fact]
        public async Task LoginAsync_WithValidCredentials_ShouldReturnAuthResponse()
        {
            // Arrange
            var request = new LoginRequest
            {
                Email = "test@example.com",
                Password = "Password123!"
            };

            var user = new ApplicationUser
            {
                Id = "user-123",
                Email = request.Email,
                UserName = request.Email,
                FirstName = "John",
                LastName = "Doe"
            };

            _userManagerMock
                .Setup(um => um.FindByEmailAsync(request.Email))
                .ReturnsAsync(user);

            _signInManagerMock
                .Setup(sm => sm.CheckPasswordSignInAsync(user, request.Password, false))
                .ReturnsAsync(SignInResult.Success);

            _userManagerMock
                .Setup(um => um.GetRolesAsync(user))
                .ReturnsAsync(new List<string> { "User" });

            // Act
            var result = await _authService.LoginAsync(request);

            // Assert
            result.Should().NotBeNull();
            result!.Email.Should().Be(request.Email);
            result.Token.Should().NotBeNullOrEmpty();
            result.Roles.Should().Contain("User");
        }

        [Fact]
        public async Task LoginAsync_WithInvalidEmail_ShouldReturnNull()
        {
            // Arrange
            var request = new LoginRequest
            {
                Email = "nonexistent@example.com",
                Password = "Password123!"
            };

            _userManagerMock
                .Setup(um => um.FindByEmailAsync(request.Email))
                .ReturnsAsync((ApplicationUser?)null);

            // Act
            var result = await _authService.LoginAsync(request);

            // Assert
            result.Should().BeNull();
        }

        [Fact]
        public async Task LoginAsync_WithInvalidPassword_ShouldReturnNull()
        {
            // Arrange
            var request = new LoginRequest
            {
                Email = "test@example.com",
                Password = "WrongPassword!"
            };

            var user = new ApplicationUser
            {
                Id = "user-123",
                Email = request.Email,
                UserName = request.Email
            };

            _userManagerMock
                .Setup(um => um.FindByEmailAsync(request.Email))
                .ReturnsAsync(user);

            _signInManagerMock
                .Setup(sm => sm.CheckPasswordSignInAsync(user, request.Password, false))
                .ReturnsAsync(SignInResult.Failed);

            // Act
            var result = await _authService.LoginAsync(request);

            // Assert
            result.Should().BeNull();
        }

        [Fact]
        public async Task ChangePasswordAsync_WithValidData_ShouldSucceed()
        {
            // Arrange
            var userId = "user-123";
            var request = new ChangePasswordRequest
            {
                CurrentPassword = "OldPassword123!",
                NewPassword = "NewPassword123!",
                ConfirmNewPassword = "NewPassword123!"
            };

            var user = new ApplicationUser
            {
                Id = userId,
                Email = "test@example.com"
            };

            _userManagerMock
                .Setup(um => um.FindByIdAsync(userId))
                .ReturnsAsync(user);

            _userManagerMock
                .Setup(um => um.ChangePasswordAsync(user, request.CurrentPassword, request.NewPassword))
                .ReturnsAsync(IdentityResult.Success);

            // Act
            var result = await _authService.ChangePasswordAsync(userId, request);

            // Assert
            result.Should().BeTrue();
        }

        [Fact]
        public async Task GetUserByIdAsync_WithValidUserId_ShouldReturnUser()
        {
            // Arrange
            var userId = "user-123";
            var user = new ApplicationUser
            {
                Id = userId,
                Email = "test@example.com",
                FirstName = "John",
                LastName = "Doe"
            };

            _userManagerMock
                .Setup(um => um.FindByIdAsync(userId))
                .ReturnsAsync(user);

            // Act
            var result = await _authService.GetUserByIdAsync(userId);

            // Assert
            result.Should().NotBeNull();
            result!.Id.Should().Be(userId);
            result.Email.Should().Be(user.Email);
        }

        [Fact]
        public async Task GetUserByIdAsync_WithInvalidUserId_ShouldReturnNull()
        {
            // Arrange
            var userId = "invalid-user-id";

            _userManagerMock
                .Setup(um => um.FindByIdAsync(userId))
                .ReturnsAsync((ApplicationUser?)null);

            // Act
            var result = await _authService.GetUserByIdAsync(userId);

            // Assert
            result.Should().BeNull();
        }
    }
}
