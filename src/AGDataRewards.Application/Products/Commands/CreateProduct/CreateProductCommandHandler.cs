using AGDataRewards.Application.Common.Interfaces;
using AGDataRewards.Application.Common.Models;
using AGDataRewards.Domain.Entities;
using MediatR;

namespace AGDataRewards.Application.Products.Commands.CreateProduct;

public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public CreateProductCommandHandler(
        IApplicationDbContext context,
        ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<Result<Guid>> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        var createdBy = _currentUser.Email ?? "system";

        var product = Product.Create(
            request.Name,
            request.Description,
            request.PointsRequired,
            request.StockQuantity,
            request.Category,
            request.ImageUrl,
            createdBy);

        _context.Products.Add(product);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<Guid>.Success(product.Id);
    }
}
