namespace Application.Features.Categories.Queries;

using Application.Common;
using Application.Common.Exceptions;
using Application.Features.Categories.DTOs;
using AutoMapper;
using Domain.Entities;
using Domain.Interfaces;
using MediatR;

public class GetCategoryByIdQueryHandler : IRequestHandler<GetCategoryByIdQuery, ApiResponse<CategoryDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetCategoryByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<ApiResponse<CategoryDto>> Handle(GetCategoryByIdQuery request, CancellationToken cancellationToken)
    {
        var category = await _unitOfWork.Repository<Category>().GetByIdAsync(request.Id)
            ?? throw new NotFoundException(nameof(Category), request.Id);

        var result = _mapper.Map<CategoryDto>(category);
        return ApiResponse<CategoryDto>.SuccessResponse(result);
    }
}
