using System.ComponentModel.DataAnnotations;

namespace SmartInventory.Core.Entities;

public class PurchaseRequestItem
{
    public long Id { get; set; }
    
    public long PurchaseRequestId { get; set; }
    public PurchaseRequest PurchaseRequest { get; set; } = null!;
    
    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;
    
    public int Quantity { get; set; }
    
    [MaxLength(500)]
    public string? Notes { get; set; }
}
