using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartInventory.Core.Entities;

public class Product
{
    public int Id { get; set; }
    
    [Required]
    [MaxLength(50)]
    public string Sku { get; set; } = string.Empty;
    
    [MaxLength(100)]
    public string? Barcode { get; set; }
    
    [Required]
    [MaxLength(250)]
    public string Name { get; set; } = string.Empty;
    
    public string? Description { get; set; }
    
    [MaxLength(100)]
    public string? Category { get; set; }
    
    [MaxLength(50)]
    public string? Unit { get; set; }
    
    [Column(TypeName = "decimal(18,2)")]
    public decimal CostPrice { get; set; }
    
    [Column(TypeName = "decimal(18,2)")]
    public decimal RetailPrice { get; set; }
    
    public int ReorderThreshold { get; set; }
    
    public int ReorderQuantity { get; set; }
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    public ICollection<Batch> Batches { get; set; } = new List<Batch>();
    public ICollection<BranchStock> BranchStocks { get; set; } = new List<BranchStock>();
    public ICollection<StockTransaction> StockTransactions { get; set; } = new List<StockTransaction>();
    public ICollection<PurchaseRequestItem> PurchaseRequestItems { get; set; } = new List<PurchaseRequestItem>();
    public ICollection<PurchaseOrderItem> PurchaseOrderItems { get; set; } = new List<PurchaseOrderItem>();
    public ICollection<TransferOrderItem> TransferOrderItems { get; set; } = new List<TransferOrderItem>();
}
