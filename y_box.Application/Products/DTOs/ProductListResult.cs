using y_box.Application.Common.DTOs;
namespace y_box.Application.Products.DTOs;

public class ProductListResult
{
    public bool Success { get; set; }
    public List<BaseProductDto> Data { get; set; } = new();
    public List<string> Errors { get; set; } = new();

    public static ProductListResult SuccessResult(List<BaseProductDto> data) => new() 
    { 
        Success = true, 
        Data = data 
    };

    public static ProductListResult Failure(string error) => new() 
    { 
        Success = false, 
        Errors = new List<string> { error } 
    };
}