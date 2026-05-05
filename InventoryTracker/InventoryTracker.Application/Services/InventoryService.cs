
using InventoryTracker.Domain.Entities;
using InventoryTracker.Application.DTOs;
using InventoryTracker.Application.Interfaces;
using InventoryTracker.Application.Exceptions;

namespace InventoryTracker.Application.Services
{
    public class InventoryService : IInventoryService
    {
        private readonly IInventoryRepository _inventoryRepo;
        private readonly ITransactionRepository _transactionRepo;

        public InventoryService(
            IInventoryRepository inventoryRepo,
            ITransactionRepository transactionRepo
        )
        {
            _inventoryRepo = inventoryRepo;
            _transactionRepo = transactionRepo;
        }

       
        public async Task CreateAsync(CreateInventoryDto dto)
        {
            if (dto == null)
                throw new BusinessException("Request data is required", 400);

            if (string.IsNullOrWhiteSpace(dto.Name))
                throw new BusinessException("Name is required", 400);

            if (dto.Quantity < 0 || dto.Threshold < 0)
                throw new BusinessException("Quantity/Threshold cannot be negative", 400);

            try
            {
                var item = new Inventory
                {
                    Name = dto.Name,
                    Quantity = dto.Quantity,
                    Threshold = dto.Threshold
                };

                await _inventoryRepo.AddAsync(item);
                await _inventoryRepo.SaveAsync();
            }
            catch (Exception)
            {
                throw new BusinessException("Database error while creating item", 500);
            }
        }

       

        public async Task<List<InventoryDto>> GetAllAsync()
        {
            try
            {
                var data = await _inventoryRepo.GetAllAsync();

                return data.Select(x => new InventoryDto
                {
                    Id = x.Id,
                    Name = x.Name,
                    Quantity = x.Quantity,
                    Threshold = x.Threshold
                }).ToList();
            }
            catch (Exception)
            {
                throw new BusinessException("Failed to fetch inventory", 500);
            }
        }

       
        public async Task AddStockAsync(StockDto dto)
        {
            if (dto == null)
                throw new BusinessException("Request data is required", 400);

            if (dto.Quantity <= 0)
                throw new BusinessException("Quantity must be greater than 0", 400);

            var item = await _inventoryRepo.GetByIdAsync(dto.InventoryId);

            if (item == null)
                throw new BusinessException($"Item with ID {dto.InventoryId} not found", 404);

            try
            {
                item.Quantity += dto.Quantity;

                await _inventoryRepo.UpdateAsync(item);

                await _transactionRepo.AddAsync(new Transaction
                {
                    InventoryId = item.Id,
                    Quantity = dto.Quantity,
                    Type = "ADD",
                    CreatedAt = DateTime.UtcNow
                });

                await _inventoryRepo.SaveAsync();
            }
            catch (Exception)
            {
                throw new BusinessException("Error while adding stock", 500);
            }
        }

      

        public async Task RemoveStockAsync(StockDto dto)
        {
            if (dto == null)
                throw new BusinessException("Request data is required", 400);

            if (dto.Quantity <= 0)
                throw new BusinessException("Quantity must be greater than 0", 400);

            var item = await _inventoryRepo.GetByIdAsync(dto.InventoryId);

            if (item == null)
                throw new BusinessException("Item not found", 404);

            if (item.Quantity < dto.Quantity)
                throw new BusinessException("Not enough stock", 400);

            try
            {
                item.Quantity -= dto.Quantity;

                await _inventoryRepo.UpdateAsync(item);

                await _transactionRepo.AddAsync(new Transaction
                {
                    InventoryId = item.Id,
                    Quantity = dto.Quantity,
                    Type = "REMOVE",
                    CreatedAt = DateTime.UtcNow
                });

                await _inventoryRepo.SaveAsync();
            }
            catch (Exception)
            {
                throw new BusinessException("Error while removing stock", 500);
            }
        }


        public async Task<InventoryDto> GetByIdAsync(int id)
        {
            if (id <= 0)
                throw new BusinessException("Invalid ID", 400);

            var item = await _inventoryRepo.GetByIdAsync(id);

            if (item == null)
                throw new BusinessException("Item not found", 404);

            return new InventoryDto
            {
                Id = item.Id,
                Name = item.Name,
                Quantity = item.Quantity
            };
        }

        public async Task UpdateAsync(UpdateInventoryDto dto)
        {
            if (dto == null)
                throw new BusinessException("Request data is required", 400);

            if (string.IsNullOrWhiteSpace(dto.Name))
                throw new BusinessException("Name is required", 400);

            var item = await _inventoryRepo.GetByIdAsync(dto.Id);

            if (item == null)
                throw new BusinessException("Item not found", 404);

            try
            {
                item.Name = dto.Name;
                item.Threshold = dto.Threshold;

                await _inventoryRepo.UpdateAsync(item);
                await _inventoryRepo.SaveAsync();
            }
            catch (Exception)
            {
                throw new BusinessException("Error while updating item", 500);
            }
        }


        public async Task DeleteAsync(int id)
        {
            if (id <= 0)
                throw new BusinessException("Invalid ID", 400);

            var item = await _inventoryRepo.GetByIdAsync(id);

            if (item == null)
                throw new BusinessException("Item not found", 404);

            try
            {
                await _inventoryRepo.DeleteAsync(item);
                await _inventoryRepo.SaveAsync();
            }
            catch (Exception)
            {
                throw new BusinessException("Error while deleting item", 500);
            }
        }

        

        public async Task<InventoryReportDto> GetReportAsync()
        {
            try
            {
                var items = await _inventoryRepo.GetAllAsync();
                var lowStockItems = await _inventoryRepo.GetLowStockAsync();

                var lowStockDto = lowStockItems.Select(x => new LowStockItemDto
                {
                    Id = x.Id,
                    Name = x.Name,
                    Quantity = x.Quantity
                }).ToList();

                return new InventoryReportDto
                {
                    TotalItems = items.Count,
                    TotalQuantity = items.Sum(x => x.Quantity),
                    LowStockCount = lowStockDto.Count,
                    LowStockItems = lowStockDto
                };
            }
            catch (Exception)
            {
                throw new BusinessException("Failed to generate report", 500);
            }
        }

       

        public async Task<List<LowStockItemDto>> GetLowStockAsync()
        {
            try
            {
                var lowStockItems = await _inventoryRepo.GetLowStockAsync();

                return lowStockItems.Select(x => new LowStockItemDto
                {
                    Id = x.Id,
                    Name = x.Name,
                    Quantity = x.Quantity
                }).ToList();
            }
            catch (Exception)
            {
                throw new BusinessException("Failed to fetch low stock items", 500);
            }
        }

        public async Task<List<TransactionDto>> GetTransactionsAsync()
        {
            try
            {
                var transactions = await _transactionRepo.GetAllAsync();

                return transactions.Select(t => new TransactionDto
                {
                    Id = t.Id,
                    InventoryId = t.InventoryId,
                    Quantity = t.Quantity,
                    Type = t.Type,
                    CreatedAt = t.CreatedAt
                }).ToList();
            }
            catch (Exception)
            {
                throw new BusinessException("Failed to fetch transactions", 500);
            }
        }
    }
}