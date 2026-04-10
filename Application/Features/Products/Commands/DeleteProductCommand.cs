namespace Application.Features.Products.Commands;

using Application.Common;
using MediatR;

public record DeleteProductCommand(Guid Id) : IRequest<ApiResponse<string>>;
