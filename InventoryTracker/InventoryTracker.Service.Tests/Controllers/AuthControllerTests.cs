using Xunit;
using Moq;
using Microsoft.AspNetCore.Mvc;
using InventoryTracker.API.Controllers;
using InventoryTracker.Application.Interfaces;
using InventoryTracker.Application.DTOs;

public class AuthControllerTests
{
    private readonly Mock<IAuthService> _serviceMock;
    private readonly AuthController _controller;

    public AuthControllerTests()
    {
        _serviceMock = new Mock<IAuthService>();
        _controller = new AuthController(_serviceMock.Object);
    }

    [Fact]
    public async Task Register_ShouldReturnOk()
    {
        var dto = new RegisterDto { Username = "test", Password = "123" };

        var result = await _controller.Register(dto);

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Equal("User Registered", ok.Value);

        _serviceMock.Verify(x => x.RegisterAsync(dto), Times.Once);
    }

    [Fact]
    public async Task Login_ShouldReturnToken()
    {
        var dto = new LoginDto { Username = "test", Password = "123" };

        _serviceMock.Setup(x => x.LoginAsync(dto))
            .ReturnsAsync("token123");

        var result = await _controller.Login(dto);

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Equal("token123", ok.Value);
    }

    [Fact]
    public async Task Login_ShouldThrow_WhenServiceFails()
    {
        var dto = new LoginDto { Username = "test", Password = "123" };

        _serviceMock.Setup(x => x.LoginAsync(dto))
            .ThrowsAsync(new Exception());

        await Assert.ThrowsAsync<Exception>(() =>
            _controller.Login(dto));
    }
}