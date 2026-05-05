using Xunit;
using Moq;
using InventoryTracker.Application.Services;
using InventoryTracker.Application.Interfaces;
using InventoryTracker.Application.DTOs;
using InventoryTracker.Domain.Entities;
using InventoryTracker.Application.Exceptions;


public class InventoryServiceTests
{
    private readonly Mock<IInventoryRepository> _inventoryRepoMock;
    private readonly Mock<ITransactionRepository> _transactionRepoMock;
    private readonly InventoryService _service;

    public InventoryServiceTests()
    {
        _inventoryRepoMock = new Mock<IInventoryRepository>();
        _transactionRepoMock = new Mock<ITransactionRepository>();

        _service = new InventoryService(
            _inventoryRepoMock.Object,
            _transactionRepoMock.Object
        );
    }

    [Fact]
    public async Task CreateAsync_ShouldThrow_WhenDtoNull()
    {
        await Assert.ThrowsAsync<BusinessException>(() =>
            _service.CreateAsync(null));
    }

    [Fact]
    public async Task CreateAsync_ShouldThrow_WhenNameEmpty()
    {
        var dto = new CreateInventoryDto { Name = "", Quantity = 1, Threshold = 1 };

        await Assert.ThrowsAsync<BusinessException>(() =>
            _service.CreateAsync(dto));
    }

    [Fact]
    public async Task CreateAsync_ShouldThrow_WhenNegativeValues()
    {
        var dto = new CreateInventoryDto
        {
            Name = "Item",
            Quantity = -1,
            Threshold = -1
        };

        await Assert.ThrowsAsync<BusinessException>(() =>
            _service.CreateAsync(dto));
    }

    [Fact]
    public async Task CreateAsync_ShouldThrow_WhenDbFails()
    {
        var dto = new CreateInventoryDto
        {
            Name = "Item",
            Quantity = 10,
            Threshold = 5
        };

        _inventoryRepoMock.Setup(x => x.AddAsync(It.IsAny<Inventory>()))
            .ThrowsAsync(new Exception());

        await Assert.ThrowsAsync<BusinessException>(() =>
            _service.CreateAsync(dto));
    }

    [Fact]
    public async Task CreateAsync_ShouldSave_WhenValid()
    {
        var dto = new CreateInventoryDto
        {
            Name = "Item",
            Quantity = 10,
            Threshold = 5
        };

        await _service.CreateAsync(dto);

        _inventoryRepoMock.Verify(x => x.AddAsync(It.IsAny<Inventory>()), Times.Once);
        _inventoryRepoMock.Verify(x => x.SaveAsync(), Times.Once);
    }

    [Fact]
    public async Task GetAllAsync_ShouldThrow_WhenDbFails()
    {
        _inventoryRepoMock.Setup(x => x.GetAllAsync())
            .ThrowsAsync(new Exception());

        await Assert.ThrowsAsync<BusinessException>(() =>
            _service.GetAllAsync());
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnMappedData()
    {
        _inventoryRepoMock.Setup(x => x.GetAllAsync())
            .ReturnsAsync(new List<Inventory>
            {
                new Inventory { Id = 1, Name = "Item", Quantity = 10, Threshold = 5 }
            });

        var result = await _service.GetAllAsync();

        Assert.Single(result);
        Assert.Equal("Item", result[0].Name);
    }

 

    [Fact]
    public async Task AddStockAsync_ShouldThrow_WhenDtoNull()
    {
        await Assert.ThrowsAsync<BusinessException>(() =>
            _service.AddStockAsync(null));
    }

    [Fact]
    public async Task AddStockAsync_ShouldThrow_WhenQuantityInvalid()
    {
        var dto = new StockDto { InventoryId = 1, Quantity = 0 };

        await Assert.ThrowsAsync<BusinessException>(() =>
            _service.AddStockAsync(dto));
    }

    [Fact]
    public async Task AddStockAsync_ShouldThrow_WhenItemNotFound()
    {
        _inventoryRepoMock.Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync((Inventory)null);

        var dto = new StockDto { InventoryId = 1, Quantity = 5 };

        await Assert.ThrowsAsync<BusinessException>(() =>
            _service.AddStockAsync(dto));
    }

    [Fact]
    public async Task AddStockAsync_ShouldThrow_WhenDbFails()
    {
        var item = new Inventory { Id = 1, Quantity = 10 };

        _inventoryRepoMock.Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(item);

        _inventoryRepoMock.Setup(x => x.UpdateAsync(item))
            .ThrowsAsync(new Exception());

        var dto = new StockDto { InventoryId = 1, Quantity = 5 };

        await Assert.ThrowsAsync<BusinessException>(() =>
            _service.AddStockAsync(dto));
    }

    [Fact]
    public async Task AddStockAsync_ShouldWork_WhenValid()
    {
        var item = new Inventory { Id = 1, Quantity = 10 };

        _inventoryRepoMock.Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(item);

        var dto = new StockDto { InventoryId = 1, Quantity = 5 };

        await _service.AddStockAsync(dto);

        Assert.Equal(15, item.Quantity);

        _inventoryRepoMock.Verify(x => x.UpdateAsync(item), Times.Once);
        _transactionRepoMock.Verify(x => x.AddAsync(It.IsAny<Transaction>()), Times.Once);
        _inventoryRepoMock.Verify(x => x.SaveAsync(), Times.Once);
    }

    [Fact]
    public async Task RemoveStockAsync_ShouldThrow_WhenDtoNull()
    {
        await Assert.ThrowsAsync<BusinessException>(() =>
            _service.RemoveStockAsync(null));
    }

    [Fact]
    public async Task RemoveStockAsync_ShouldThrow_WhenQuantityInvalid()
    {
        var dto = new StockDto { InventoryId = 1, Quantity = 0 };

        await Assert.ThrowsAsync<BusinessException>(() =>
            _service.RemoveStockAsync(dto));
    }

    [Fact]
    public async Task RemoveStockAsync_ShouldThrow_WhenItemNotFound()
    {
        _inventoryRepoMock.Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync((Inventory)null);

        var dto = new StockDto { InventoryId = 1, Quantity = 5 };

        await Assert.ThrowsAsync<BusinessException>(() =>
            _service.RemoveStockAsync(dto));
    }

    [Fact]
    public async Task RemoveStockAsync_ShouldThrow_WhenNotEnoughStock()
    {
        var item = new Inventory { Id = 1, Quantity = 2 };

        _inventoryRepoMock.Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(item);

        var dto = new StockDto { InventoryId = 1, Quantity = 5 };

        await Assert.ThrowsAsync<BusinessException>(() =>
            _service.RemoveStockAsync(dto));
    }

    [Fact]
    public async Task RemoveStockAsync_ShouldThrow_WhenDbFails()
    {
        var item = new Inventory { Id = 1, Quantity = 10 };

        _inventoryRepoMock.Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(item);

        _inventoryRepoMock.Setup(x => x.UpdateAsync(item))
            .ThrowsAsync(new Exception());

        var dto = new StockDto { InventoryId = 1, Quantity = 5 };

        await Assert.ThrowsAsync<BusinessException>(() =>
            _service.RemoveStockAsync(dto));
    }

    [Fact]
    public async Task RemoveStockAsync_ShouldUpdate_WhenValid()
    {
        var item = new Inventory { Id = 1, Quantity = 10 };

        _inventoryRepoMock.Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(item);

        var dto = new StockDto { InventoryId = 1, Quantity = 5 };

        await _service.RemoveStockAsync(dto);

        Assert.Equal(5, item.Quantity);
    }

    [Fact]
    public async Task GetByIdAsync_ShouldThrow_WhenInvalidId()
    {
        await Assert.ThrowsAsync<BusinessException>(() =>
            _service.GetByIdAsync(0));
    }

    [Fact]
    public async Task GetByIdAsync_ShouldThrow_WhenNotFound()
    {
        _inventoryRepoMock.Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync((Inventory)null);

        await Assert.ThrowsAsync<BusinessException>(() =>
            _service.GetByIdAsync(1));
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnItem()
    {
        _inventoryRepoMock.Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(new Inventory { Id = 1, Name = "Item", Quantity = 10 });

        var result = await _service.GetByIdAsync(1);

        Assert.Equal(1, result.Id);
    }

    [Fact]
    public async Task UpdateAsync_ShouldThrow_WhenDtoNull()
    {
        await Assert.ThrowsAsync<BusinessException>(() =>
            _service.UpdateAsync(null));
    }

    [Fact]
    public async Task UpdateAsync_ShouldThrow_WhenNameEmpty()
    {
        var dto = new UpdateInventoryDto { Id = 1, Name = "" };

        await Assert.ThrowsAsync<BusinessException>(() =>
            _service.UpdateAsync(dto));
    }

    [Fact]
    public async Task UpdateAsync_ShouldThrow_WhenItemNotFound()
    {
        _inventoryRepoMock.Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync((Inventory)null);

        var dto = new UpdateInventoryDto { Id = 1, Name = "New", Threshold = 5 };

        await Assert.ThrowsAsync<BusinessException>(() =>
            _service.UpdateAsync(dto));
    }

    [Fact]
    public async Task UpdateAsync_ShouldThrow_WhenDbFails()
    {
        var item = new Inventory { Id = 1 };

        _inventoryRepoMock.Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(item);

        _inventoryRepoMock.Setup(x => x.UpdateAsync(item))
            .ThrowsAsync(new Exception());

        var dto = new UpdateInventoryDto
        {
            Id = 1,
            Name = "Updated",
            Threshold = 10
        };

        await Assert.ThrowsAsync<BusinessException>(() =>
            _service.UpdateAsync(dto));
    }

    [Fact]
    public async Task UpdateAsync_ShouldUpdate_WhenValid()
    {
        var item = new Inventory { Id = 1, Name = "Old" };

        _inventoryRepoMock.Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(item);

        var dto = new UpdateInventoryDto
        {
            Id = 1,
            Name = "New",
            Threshold = 10
        };

        await _service.UpdateAsync(dto);

        Assert.Equal("New", item.Name);
    }

    [Fact]
    public async Task DeleteAsync_ShouldThrow_WhenInvalidId()
    {
        await Assert.ThrowsAsync<BusinessException>(() =>
            _service.DeleteAsync(0));
    }

    [Fact]
    public async Task DeleteAsync_ShouldThrow_WhenItemNotFound()
    {
        _inventoryRepoMock.Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync((Inventory)null);

        await Assert.ThrowsAsync<BusinessException>(() =>
            _service.DeleteAsync(1));
    }

    [Fact]
    public async Task DeleteAsync_ShouldThrow_WhenDbFails()
    {
        var item = new Inventory { Id = 1 };

        _inventoryRepoMock.Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(item);

        _inventoryRepoMock.Setup(x => x.DeleteAsync(item))
            .ThrowsAsync(new Exception());

        await Assert.ThrowsAsync<BusinessException>(() =>
            _service.DeleteAsync(1));
    }

    [Fact]
    public async Task DeleteAsync_ShouldDelete_WhenValid()
    {
        var item = new Inventory { Id = 1 };

        _inventoryRepoMock.Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(item);

        await _service.DeleteAsync(1);

        _inventoryRepoMock.Verify(x => x.DeleteAsync(item), Times.Once);
        _inventoryRepoMock.Verify(x => x.SaveAsync(), Times.Once);
    }

    [Fact]
    public async Task GetReportAsync_ShouldThrow_WhenDbFails()
    {
        _inventoryRepoMock.Setup(x => x.GetAllAsync())
            .ThrowsAsync(new Exception());

        await Assert.ThrowsAsync<BusinessException>(() =>
            _service.GetReportAsync());
    }

    [Fact]
    public async Task GetReportAsync_ShouldReturnReport()
    {
        _inventoryRepoMock.Setup(x => x.GetAllAsync())
            .ReturnsAsync(new List<Inventory>
            {
                new Inventory { Id = 1, Quantity = 10 }
            });

        _inventoryRepoMock.Setup(x => x.GetLowStockAsync())
            .ReturnsAsync(new List<Inventory>());

        var result = await _service.GetReportAsync();

        Assert.Equal(1, result.TotalItems);
    }

 

    [Fact]
    public async Task GetLowStockAsync_ShouldReturnData()
    {
        _inventoryRepoMock.Setup(x => x.GetLowStockAsync())
            .ReturnsAsync(new List<Inventory>
            {
                new Inventory { Id = 1, Name = "Item", Quantity = 2 }
            });

        var result = await _service.GetLowStockAsync();

        Assert.Single(result);
    }



    [Fact]
    public async Task GetTransactionsAsync_ShouldThrow_WhenDbFails()
    {
        _transactionRepoMock.Setup(x => x.GetAllAsync())
            .ThrowsAsync(new Exception());

        await Assert.ThrowsAsync<BusinessException>(() =>
            _service.GetTransactionsAsync());
    }

    [Fact]
    public async Task GetTransactionsAsync_ShouldReturnData()
    {
        _transactionRepoMock.Setup(x => x.GetAllAsync())
            .ReturnsAsync(new List<Transaction>
            {
                new Transaction { Id = 1, InventoryId = 1, Quantity = 5, Type = "ADD" }
            });

        var result = await _service.GetTransactionsAsync();

        Assert.Single(result);
    }
}