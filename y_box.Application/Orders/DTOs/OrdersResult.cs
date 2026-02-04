using y_box.Domain.Entities;

namespace y_box.Application.Orders.DTOs;

public class OrdersResult
{
    public int Id { get; set; }
    public int IdUser{ get; set; }
    public List<Product> Products { get; set; } // List of products
    public string Street{ get; set; }
    public string City{ get; set; }
    public string Zip{ get; set; }
    public int PayType { get; set; }
    public string Status { get; set; }
    public int SummCart { get; set; } 
    public DateTime CreatedAt { get; set; } 
}