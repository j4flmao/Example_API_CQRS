namespace Application.Features.Products.Commands;

using Application.Common;
using Application.Features.Products.DTOs;
using MediatR;

public record CreateProductCommand(CreateProductDto Dto) : IRequest<ApiResponse<ProductDto>>;
