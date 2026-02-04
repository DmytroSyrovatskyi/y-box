namespace y_box.Domain.Entities;

public class Order
{
    public int Id { get; set; }
    public int UserId { get; set; }
    
    public string Street { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Zip { get; set; } = string.Empty;
    
    public int PayType { get; set; }
    public int SummCart { get; set; }
    public string UserCart { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}