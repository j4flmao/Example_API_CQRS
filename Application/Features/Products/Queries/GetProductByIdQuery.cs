namespace Application.Features.Products.Queries;

using Application.Common;
using Application.Features.Products.DTOs;
using MediatR;

public record GetProductByIdQuery(Guid Id) : IRequest<ApiResponse<ProductDto>>;
