using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartInventory.Core.Entities;

public class BranchStock
{
    public long Id { get; set; }
    
    public int BranchId { get; set; }
    public Branch Branch { get; set; } = null!;
    
    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;
    
    public long? BatchId { get; set; }
    public Batch? Batch { get; set; }
    
    public int Quantity { get; set; }
    
    public int ReservedQuantity { get; set; } = 0;
    
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
