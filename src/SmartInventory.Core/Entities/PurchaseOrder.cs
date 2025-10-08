using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartInventory.Core.Entities;

public class PurchaseOrder
{
    public long Id { get; set; }
    
    [Required]
    [MaxLength(100)]
    public string PoNumber { get; set; } = string.Empty;
    
    public int VendorId { get; set; }
    public Vendor Vendor { get; set; } = null!;
    
    public long OrderedBy { get; set; }
    public User OrderedByUser { get; set; } = null!;
    
    public int BranchId { get; set; }
    public Branch Branch { get; set; } = null!;
    
    [Required]
    [MaxLength(50)]
    public string Status { get; set; } = "Open"; // Open, PartiallyReceived, Completed, Cancelled
    
    [Column(TypeName = "decimal(18,2)")]
    public decimal TotalAmount { get; set; }
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    public ICollection<PurchaseOrderItem> Items { get; set; } = new List<PurchaseOrderItem>();
}
