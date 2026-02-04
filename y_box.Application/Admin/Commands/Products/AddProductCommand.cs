using MediatR;
using Microsoft.AspNetCore.Http;
using y_box.Application.Common.DTOs;
using y_box.Application.Interfaces;

namespace y_box.Application.Admin.Commands.Products;

public record AddProductCommand(
    string ProductName,
    decimal Price,
    int Stock,
    string Category,
    string SpecificationsJson,
    string Description,
    string Token,
    List<IFormFile> Images
) : IRequest<StatusResult>, IAdminRequest;
