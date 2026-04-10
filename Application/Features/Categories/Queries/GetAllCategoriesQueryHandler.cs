namespace Application.Features.Categories.Queries;

using Application.Features.Categories.DTOs;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using Domain.Entities;
using Domain.Interfaces;
using MediatR;

public class GetAllCategoriesQueryHandler : IRequestHandler<GetAllCategoriesQuery, IQueryable<CategoryDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetAllCategoriesQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public Task<IQueryable<CategoryDto>> Handle(GetAllCategoriesQuery request, CancellationToken cancellationToken)
    {
        var categories = _unitOfWork.Repository<Category>()
            .GetAll()
            .ProjectTo<CategoryDto>(_mapper.ConfigurationProvider);

        return Task.FromResult(categories);
    }
}
