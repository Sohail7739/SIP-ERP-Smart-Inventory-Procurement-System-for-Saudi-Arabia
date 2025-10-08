using System.ComponentModel.DataAnnotations;

namespace SmartInventory.Core.Entities;

public class TransferOrderItem
{
    public long Id { get; set; }
    
    public long TransferOrderId { get; set; }
    public TransferOrder TransferOrder { get; set; } = null!;
    
    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;
    
    public long? BatchId { get; set; }
    public Batch? Batch { get; set; }
    
    public int Quantity { get; set; }
}
