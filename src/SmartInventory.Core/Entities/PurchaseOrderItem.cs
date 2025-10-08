using System.ComponentModel.DataAnnotations;

namespace SmartInventory.Core.Entities;

public class PurchaseOrderItem
{
    public long Id { get; set; }
    
    public long PurchaseOrderId { get; set; }
    public PurchaseOrder PurchaseOrder { get; set; } = null!;
    
    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;
    
    [MaxLength(100)]
    public string? BatchNumber { get; set; }
    
    public int OrderedQuantity { get; set; }
    
    public int ReceivedQuantity { get; set; } = 0;
}
