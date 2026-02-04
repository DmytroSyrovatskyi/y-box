using MediatR;
using y_box.Application.Common.DTOs;
using y_box.Application.Interfaces;

namespace y_box.Application.Admin.Commands.Products;

public record DeleteProductCommand(int Id, string Category, string Token) : IRequest<StatusResult>, IAdminRequest;