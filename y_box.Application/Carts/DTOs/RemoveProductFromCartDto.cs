namespace y_box.Application.Carts.DTOs;

public class RemoveProductFromCartDto
{
    public int IdProduct { get; set; } = default!;
    public string Token { get; set; } = default!;
}
