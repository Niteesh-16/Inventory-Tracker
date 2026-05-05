
namespace InventoryTracker.Application.DTOs
{
    public class TransactionDto
    {
        public int Id { get; set; }
        public int InventoryId { get; set; }
        public int Quantity { get; set; }
        public string Type { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
