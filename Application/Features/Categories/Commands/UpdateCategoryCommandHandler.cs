namespace Application.Features.Categories.Commands;

using Application.Common;
using Application.Common.Exceptions;
using Application.Features.Categories.DTOs;
using AutoMapper;
using Domain.Entities;
using Domain.Interfaces;
using MediatR;

public class UpdateCategoryCommandHandler : IRequestHandler<UpdateCategoryCommand, ApiResponse<CategoryDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public UpdateCategoryCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<ApiResponse<CategoryDto>> Handle(UpdateCategoryCommand request, CancellationToken cancellationToken)
    {
        var category = await _unitOfWork.Repository<Category>().GetByIdAsync(request.Id)
            ?? throw new NotFoundException(nameof(Category), request.Id);

        _mapper.Map(request.Dto, category);
        category.UpdatedAt = DateTime.UtcNow;

        _unitOfWork.Repository<Category>().Update(category);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var result = _mapper.Map<CategoryDto>(category);
        return ApiResponse<CategoryDto>.SuccessResponse(result, "Category updated successfully.");
    }
}
