using MediatR;
using y_box.Application.Interfaces;
using y_box.Application.Common.DTOs;

namespace y_box.Application.Common.Behaviors;

public class AdminAuthorizationBehavior<TRequest, TResponse> 
    : IPipelineBehavior<TRequest, TResponse> 
    where TRequest : IAdminRequest
    where TResponse : StatusResult
{
    private readonly IJwtValidator _jwtValidator;

    public AdminAuthorizationBehavior(IJwtValidator jwtValidator)
    {
        _jwtValidator = jwtValidator;
    }

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        var role = _jwtValidator.GetRoleFromToken(request.Token);
        
        Console.WriteLine($"[AuthBehavior] Checking role for request: {typeof(TRequest).Name}. User role: {role}");

        if (!role.Equals("ADMIN", StringComparison.OrdinalIgnoreCase))
        {
            return (TResponse)StatusResult.Failure("Access Denied: Administrator rights required.");
        }

        return await next();
    }
}