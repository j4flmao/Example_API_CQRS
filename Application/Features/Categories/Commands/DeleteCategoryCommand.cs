namespace Application.Features.Categories.Commands;

using Application.Common;
using MediatR;

public record DeleteCategoryCommand(Guid Id) : IRequest<ApiResponse<string>>;
