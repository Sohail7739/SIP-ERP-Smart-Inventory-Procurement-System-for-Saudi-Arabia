using System.ComponentModel.DataAnnotations;

namespace SmartInventory.Core.Entities;

public class Notification
{
    public long Id { get; set; }
    
    [Required]
    [MaxLength(100)]
    public string Type { get; set; } = string.Empty;
    
    public long? UserId { get; set; }
    public User? User { get; set; }
    
    public int? BranchId { get; set; }
    public Branch? Branch { get; set; }
    
    [Required]
    [MaxLength(1000)]
    public string Message { get; set; } = string.Empty;
    
    public bool IsRead { get; set; } = false;
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
