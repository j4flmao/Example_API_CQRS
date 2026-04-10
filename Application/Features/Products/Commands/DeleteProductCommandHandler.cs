namespace Application.Features.Products.Commands;

using Application.Common;
using Application.Common.Exceptions;
using Domain.Entities;
using Domain.Interfaces;
using MediatR;

public class DeleteProductCommandHandler : IRequestHandler<DeleteProductCommand, ApiResponse<string>>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeleteProductCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<ApiResponse<string>> Handle(DeleteProductCommand request, CancellationToken cancellationToken)
    {
        var product = await _unitOfWork.Repository<Product>().GetByIdAsync(request.Id)
            ?? throw new NotFoundException(nameof(Product), request.Id);

        _unitOfWork.Repository<Product>().SoftDelete(product);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ApiResponse<string>.SuccessResponse("Deleted", "Product deleted successfully.");
    }
}
