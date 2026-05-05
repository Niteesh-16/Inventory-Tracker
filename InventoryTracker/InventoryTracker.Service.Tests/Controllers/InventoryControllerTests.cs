using Xunit;
using Moq;
using Microsoft.AspNetCore.Mvc;
using InventoryTracker.API.Controllers;
using InventoryTracker.Application.Interfaces;
using InventoryTracker.Application.DTOs;

public class InventoryControllerTests
{
    private readonly Mock<IInventoryService> _serviceMock;
    private readonly InventoryController _controller;

    public InventoryControllerTests()
    {
        _serviceMock = new Mock<IInventoryService>();
        _controller = new InventoryController(_serviceMock.Object);
    }

    [Fact]
    public async Task Create_ShouldReturnOk()
    {
        var dto = new CreateInventoryDto { Name = "Item", Quantity = 10, Threshold = 5 };

        var result = await _controller.Create(dto);

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Equal("Inventory created successfully", ok.Value);

        _serviceMock.Verify(x => x.CreateAsync(dto), Times.Once);
    }

    [Fact]
    public async Task GetAll_ShouldReturnData()
    {
        _serviceMock.Setup(x => x.GetAllAsync())
            .ReturnsAsync(new List<InventoryDto>());

        var result = await _controller.GetAll();

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.NotNull(ok.Value);
    }

    [Fact]
    public async Task AddStock_ShouldReturnOk()
    {
        var dto = new StockDto { InventoryId = 1, Quantity = 5 };

        var result = await _controller.AddStock(dto);

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Equal("Stock added successfully", ok.Value);

        _serviceMock.Verify(x => x.AddStockAsync(dto), Times.Once);
    }

    [Fact]
    public async Task RemoveStock_ShouldReturnOk()
    {
        var dto = new StockDto { InventoryId = 1, Quantity = 5 };

        var result = await _controller.RemoveStock(dto);

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Equal("Stock removed successfully", ok.Value);
    }

    [Fact]
    public async Task Update_ShouldReturnOk()
    {
        var dto = new UpdateInventoryDto { Id = 1, Name = "New", Threshold = 5 };

        var result = await _controller.Update(dto);

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Equal("Updated successfully", ok.Value);
    }

    [Fact]
    public async Task Delete_ShouldReturnOk()
    {
        var result = await _controller.Delete(1);

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Equal("Deleted successfully", ok.Value);
    }

    [Fact]
    public async Task GetReport_ShouldReturnData()
    {
        _serviceMock.Setup(x => x.GetReportAsync())
            .ReturnsAsync(new InventoryReportDto());

        var result = await _controller.GetReport();

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.NotNull(ok.Value);
    }

    [Fact]
    public async Task GetLowStock_ShouldReturnData()
    {
        _serviceMock.Setup(x => x.GetLowStockAsync())
            .ReturnsAsync(new List<LowStockItemDto>());

        var result = await _controller.GetLowStock();

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.NotNull(ok.Value);
    }

    [Fact]
    public async Task GetTransactions_ShouldReturnData()
    {
        _serviceMock.Setup(x => x.GetTransactionsAsync())
            .ReturnsAsync(new List<TransactionDto>());

        var result = await _controller.GetTransactions();

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.NotNull(ok.Value);
    }

    [Fact]
    public async Task Create_ShouldThrow_WhenServiceFails()
    {
        var dto = new CreateInventoryDto();

        _serviceMock.Setup(x => x.CreateAsync(dto))
            .ThrowsAsync(new Exception());

        await Assert.ThrowsAsync<Exception>(() =>
            _controller.Create(dto));
    }
}