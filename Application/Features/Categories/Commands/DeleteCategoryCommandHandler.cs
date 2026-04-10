namespace Application.Features.Categories.Commands;

using Application.Common;
using Application.Common.Exceptions;
using Domain.Entities;
using Domain.Interfaces;
using MediatR;

public class DeleteCategoryCommandHandler : IRequestHandler<DeleteCategoryCommand, ApiResponse<string>>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeleteCategoryCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<ApiResponse<string>> Handle(DeleteCategoryCommand request, CancellationToken cancellationToken)
    {
        var category = await _unitOfWork.Repository<Category>().GetByIdAsync(request.Id)
            ?? throw new NotFoundException(nameof(Category), request.Id);

        _unitOfWork.Repository<Category>().SoftDelete(category);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ApiResponse<string>.SuccessResponse("Deleted", "Category deleted successfully.");
    }
}
