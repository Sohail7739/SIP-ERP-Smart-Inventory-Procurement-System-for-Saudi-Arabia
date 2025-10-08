using System.ComponentModel.DataAnnotations;

namespace SmartInventory.Core.Entities;

public class TransferOrder
{
    public long Id { get; set; }
    
    [Required]
    [MaxLength(100)]
    public string TransferNumber { get; set; } = string.Empty;
    
    public int FromBranchId { get; set; }
    public Branch FromBranch { get; set; } = null!;
    
    public int ToBranchId { get; set; }
    public Branch ToBranch { get; set; } = null!;
    
    [Required]
    [MaxLength(50)]
    public string Status { get; set; } = "Created"; // Created, Dispatched, Delivered, Cancelled
    
    public long CreatedBy { get; set; }
    public User CreatedByUser { get; set; } = null!;
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    public ICollection<TransferOrderItem> Items { get; set; } = new List<TransferOrderItem>();
}
