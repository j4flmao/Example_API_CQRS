namespace Application.Features.Products.Queries;

using Application.Features.Products.DTOs;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using Domain.Entities;
using Domain.Interfaces;
using MediatR;

public class GetAllProductsQueryHandler : IRequestHandler<GetAllProductsQuery, IQueryable<ProductDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetAllProductsQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public Task<IQueryable<ProductDto>> Handle(GetAllProductsQuery request, CancellationToken cancellationToken)
    {
        var products = _unitOfWork.Repository<Product>()
            .GetAll()
            .ProjectTo<ProductDto>(_mapper.ConfigurationProvider);

        return Task.FromResult(products);
    }
}
