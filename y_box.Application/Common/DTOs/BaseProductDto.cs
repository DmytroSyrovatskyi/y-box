namespace y_box.Application.Common.DTOs;

public class BaseProductDto
{
    public int ProductId { get; set; }
    public string ProductName { get; set; }
    
    public string CategoryName { get; set; }
    public int Price {get; set;}
    public string ImgPath {get; set;}
    public int Quantity  { get; set; }
    public string Description { get; set; }
    
}