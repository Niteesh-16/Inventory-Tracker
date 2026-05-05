
using InventoryTracker.Application.Interfaces;
using InventoryTracker.Domain.Entities;
using InventoryTracker.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
namespace InventoryTracker.Infrastructure.Repositories
{
    public class TransactionRepository: ITransactionRepository
    {

        private readonly AppDbContext _context;

        public TransactionRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Transaction transaction)
        {
            await _context.Transactions.AddAsync(transaction);
        }

        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }

        public async Task<List<Transaction>> GetAllAsync()
        {
            return await _context.Transactions
                .OrderByDescending(t => t.CreatedAt)
                .Take(5)
                .ToListAsync();
        }
    }
}
