namespace y_box.Application.Products.DTOs;

public class ProductDetailsResult
{
    public bool Success { get; set; }
    public ProductDetailsDto? Data { get; set; }
    public List<string> Errors { get; set; } = new();

    public static ProductDetailsResult SuccessResult(ProductDetailsDto data) => new() { Success = true, Data = data };
    public static ProductDetailsResult Failure(string error) => new() { Success = false, Errors = new List<string> { error } };
}