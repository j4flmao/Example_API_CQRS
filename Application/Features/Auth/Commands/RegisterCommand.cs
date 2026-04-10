namespace Application.Features.Auth.Commands;

using Application.Common;
using Application.Features.Auth.DTOs;
using MediatR;

public record RegisterCommand(RegisterDto Dto) : IRequest<ApiResponse<AuthResponseDto>>;
