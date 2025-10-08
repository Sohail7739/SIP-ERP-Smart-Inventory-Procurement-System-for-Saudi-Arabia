using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartInventory.Core.Entities;

public class StockTransaction
{
    public long Id { get; set; }
    
    [Required]
    [MaxLength(50)]
    public string TransactionType { get; set; } = string.Empty; // Inbound, Outbound, Transfer, Adjustment
    
    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;
    
    public long? BatchId { get; set; }
    public Batch? Batch { get; set; }
    
    public int? FromBranchId { get; set; }
    public Branch? FromBranch { get; set; }
    
    public int? ToBranchId { get; set; }
    public Branch? ToBranch { get; set; }
    
    public int Quantity { get; set; }
    
    [MaxLength(200)]
    public string? Reference { get; set; } // PO number, Sales invoice, etc.
    
    public long CreatedBy { get; set; }
    public User CreatedByUser { get; set; } = null!;
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
