namespace Application.Features.Categories.Commands;

using Application.Common;
using Application.Features.Categories.DTOs;
using MediatR;

public record UpdateCategoryCommand(Guid Id, UpdateCategoryDto Dto) : IRequest<ApiResponse<CategoryDto>>;
