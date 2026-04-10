namespace Application.Features.Categories.Queries;

using Application.Common;
using Application.Features.Categories.DTOs;
using MediatR;

public record GetCategoryByIdQuery(Guid Id) : IRequest<ApiResponse<CategoryDto>>;
