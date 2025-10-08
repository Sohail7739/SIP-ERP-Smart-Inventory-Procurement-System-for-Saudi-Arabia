using System.ComponentModel.DataAnnotations;

namespace SmartInventory.Core.Entities;

public class Branch
{
    public int Id { get; set; }
    
    [Required]
    [MaxLength(150)]
    public string Name { get; set; } = string.Empty;
    
    [Required]
    [MaxLength(100)]
    public string City { get; set; } = string.Empty;
    
    [Required]
    [MaxLength(500)]
    public string Address { get; set; } = string.Empty;
    
    [MaxLength(50)]
    public string? Phone { get; set; }
    
    public bool IsCentral { get; set; } = false;
    
    public ICollection<User> Users { get; set; } = new List<User>();
    public ICollection<BranchStock> BranchStocks { get; set; } = new List<BranchStock>();
    public ICollection<StockTransaction> FromTransactions { get; set; } = new List<StockTransaction>();
    public ICollection<StockTransaction> ToTransactions { get; set; } = new List<StockTransaction>();
    public ICollection<PurchaseRequest> PurchaseRequests { get; set; } = new List<PurchaseRequest>();
    public ICollection<PurchaseOrder> PurchaseOrders { get; set; } = new List<PurchaseOrder>();
    public ICollection<TransferOrder> FromTransferOrders { get; set; } = new List<TransferOrder>();
    public ICollection<TransferOrder> ToTransferOrders { get; set; } = new List<TransferOrder>();
    public ICollection<Notification> Notifications { get; set; } = new List<Notification>();
}
