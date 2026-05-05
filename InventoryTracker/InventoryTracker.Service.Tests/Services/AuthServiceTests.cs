using Xunit;
using Moq;
using Microsoft.Extensions.Configuration;
using InventoryTracker.Application.Services;
using InventoryTracker.Application.Interfaces;
using InventoryTracker.Application.DTOs;
using InventoryTracker.Domain.Entities;
using InventoryTracker.Application.Exceptions;


public class AuthServiceTests
{
    private readonly Mock<IUserRepository> _userRepoMock;
    private readonly Mock<IConfiguration> _configMock;
    private readonly AuthService _authService;

    public AuthServiceTests()
    {
        _userRepoMock = new Mock<IUserRepository>();
        _configMock = new Mock<IConfiguration>();

        _configMock.Setup(x => x["AdminSettings:SecretCode"]).Returns("secret");
        _configMock.Setup(x => x["Jwt:Key"]).Returns("THIS_IS_A_SUPER_LONG_SECRET_KEY_12345678901234567890");
        _configMock.Setup(x => x["Jwt:Issuer"]).Returns("test");
        _configMock.Setup(x => x["Jwt:Audience"]).Returns("test");

        _authService = new AuthService(_userRepoMock.Object, _configMock.Object);
    }

    [Fact]
    public async Task RegisterAsync_ShouldThrow_WhenDtoNull()
    {
        await Assert.ThrowsAsync<BusinessException>(() =>
            _authService.RegisterAsync(null));
    }

    [Fact]
    public async Task RegisterAsync_ShouldThrow_WhenFieldsEmpty()
    {
        var dto = new RegisterDto { Username = "", Password = "" };

        await Assert.ThrowsAsync<BusinessException>(() =>
            _authService.RegisterAsync(dto));
    }

    [Fact]
    public async Task RegisterAsync_ShouldThrow_WhenUserExists()
    {
        var dto = new RegisterDto { Username = "test", Password = "123" };

        _userRepoMock.Setup(x => x.GetByUsernameAsync("test"))
            .ReturnsAsync(new User());

        await Assert.ThrowsAsync<BusinessException>(() =>
            _authService.RegisterAsync(dto));
    }

    [Fact]
    public async Task RegisterAsync_ShouldCreateAdmin_WhenSecretMatches()
    {
        var dto = new RegisterDto
        {
            Username = "admin",
            Password = "123",
            AdminCode = "secret"
        };

        _userRepoMock.Setup(x => x.GetByUsernameAsync("admin"))
            .ReturnsAsync((User)null);

        await _authService.RegisterAsync(dto);

        _userRepoMock.Verify(x => x.AddAsync(It.Is<User>(u =>
            u.Role == "Admin")), Times.Once);
    }

    [Fact]
    public async Task RegisterAsync_ShouldCreateStaff_WhenSecretWrong()
    {
        var dto = new RegisterDto
        {
            Username = "user",
            Password = "123",
            AdminCode = "wrong"
        };

        _userRepoMock.Setup(x => x.GetByUsernameAsync("user"))
            .ReturnsAsync((User)null);

        await _authService.RegisterAsync(dto);

        _userRepoMock.Verify(x => x.AddAsync(It.Is<User>(u =>
            u.Role == "Staff")), Times.Once);
    }

    [Fact]
    public async Task RegisterAsync_ShouldThrow_WhenDbFails()
    {
        var dto = new RegisterDto
        {
            Username = "test",
            Password = "123"
        };

        _userRepoMock.Setup(x => x.GetByUsernameAsync("test"))
            .ReturnsAsync((User)null);

        _userRepoMock.Setup(x => x.AddAsync(It.IsAny<User>()))
            .ThrowsAsync(new Exception());

        await Assert.ThrowsAsync<BusinessException>(() =>
            _authService.RegisterAsync(dto));
    }

    [Fact]
    public async Task LoginAsync_ShouldThrow_WhenDtoNull()
    {
        await Assert.ThrowsAsync<BusinessException>(() =>
            _authService.LoginAsync(null));
    }

    [Fact]
    public async Task LoginAsync_ShouldThrow_WhenFieldsEmpty()
    {
        var dto = new LoginDto { Username = "", Password = "" };

        await Assert.ThrowsAsync<BusinessException>(() =>
            _authService.LoginAsync(dto));
    }

    [Fact]
    public async Task LoginAsync_ShouldThrow_WhenUserNotFound()
    {
        var dto = new LoginDto { Username = "test", Password = "123" };

        _userRepoMock.Setup(x => x.GetByUsernameAsync("test"))
            .ReturnsAsync((User)null);

        await Assert.ThrowsAsync<BusinessException>(() =>
            _authService.LoginAsync(dto));
    }

    [Fact]
    public async Task LoginAsync_ShouldThrow_WhenPasswordWrong()
    {
        var dto = new LoginDto { Username = "test", Password = "wrong" };

        var user = new User
        {
            Username = "test",
            Password = BCrypt.Net.BCrypt.HashPassword("correct"),
            Role = "Admin"
        };

        _userRepoMock.Setup(x => x.GetByUsernameAsync("test"))
            .ReturnsAsync(user);

        await Assert.ThrowsAsync<BusinessException>(() =>
            _authService.LoginAsync(dto));
    }

    [Fact]
    public async Task LoginAsync_ShouldReturnToken_WhenValid()
    {
        var password = "123";

        var dto = new LoginDto
        {
            Username = "test",
            Password = password
        };

        var user = new User
        {
            Username = "test",
            Password = BCrypt.Net.BCrypt.HashPassword(password),
            Role = "Admin"
        };

        _userRepoMock.Setup(x => x.GetByUsernameAsync("test"))
            .ReturnsAsync(user);

        var result = await _authService.LoginAsync(dto);

        Assert.NotNull(result);
        Assert.False(string.IsNullOrEmpty(result));
    }
}