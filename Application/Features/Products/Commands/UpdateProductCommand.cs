namespace Application.Features.Products.Commands;

using Application.Common;
using Application.Features.Products.DTOs;
using MediatR;

public record UpdateProductCommand(Guid Id, UpdateProductDto Dto) : IRequest<ApiResponse<ProductDto>>;
