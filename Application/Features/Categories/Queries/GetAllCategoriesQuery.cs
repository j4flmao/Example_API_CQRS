namespace Application.Features.Categories.Queries;

using Application.Features.Categories.DTOs;
using MediatR;

public record GetAllCategoriesQuery : IRequest<IQueryable<CategoryDto>>;
