using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartInventory.Core.Entities;

public class Batch
{
    public long Id { get; set; }
    
    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;
    
    [Required]
    [MaxLength(100)]
    public string BatchNumber { get; set; } = string.Empty;
    
    public DateOnly? ExpiryDate { get; set; }
    
    public int Quantity { get; set; }
    
    public DateOnly? ManufactureDate { get; set; }
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    public ICollection<BranchStock> BranchStocks { get; set; } = new List<BranchStock>();
    public ICollection<StockTransaction> StockTransactions { get; set; } = new List<StockTransaction>();
    public ICollection<TransferOrderItem> TransferOrderItems { get; set; } = new List<TransferOrderItem>();
}
