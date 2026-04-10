namespace Application.Features.Categories.Commands;

using Application.Common;
using Application.Features.Categories.DTOs;
using MediatR;

public record CreateCategoryCommand(CreateCategoryDto Dto) : IRequest<ApiResponse<CategoryDto>>;
