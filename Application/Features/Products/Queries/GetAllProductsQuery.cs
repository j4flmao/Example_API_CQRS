namespace Application.Features.Products.Queries;

using Application.Features.Products.DTOs;
using MediatR;

public record GetAllProductsQuery : IRequest<IQueryable<ProductDto>>;
