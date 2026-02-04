namespace y_box.Application.Carts.DTOs;

public class AddToCartResult
{
    // Indicates if the product was successfully added to the cart
    public bool Success { get; set; }
    
    public string? UserName { get; set; }
    public int? IdPage { get; set; }
    public string? Token { get; set; }
    
    // List of error messages if success is false
    public List<string> Errors { get; set; } = new();

    // Factory method for a successful operation
    public static AddToCartResult SuccessResult(string token, string userName, int idPage) => new()
    {
        Success = true,
        Token = token,
        UserName = userName,
        IdPage = idPage
    };

    // Factory method for a failed operation
    public static AddToCartResult Failure(string errorMessage) => new()
    {
        Success = false,
        Errors = new List<string> { errorMessage }
    };
}