using AGDataRewards.Application.Common.Exceptions;
using AGDataRewards.Application.Common.Interfaces;
using AGDataRewards.Application.Common.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AGDataRewards.Application.Products.Commands.UpdateProduct;

public class UpdateProductCommandHandler : IRequestHandler<UpdateProductCommand, Result>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public UpdateProductCommandHandler(
        IApplicationDbContext context,
        ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<Result> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
    {
        var product = await _context.Products
            .FirstOrDefaultAsync(p => p.Id == request.ProductId, cancellationToken);

        if (product == null)
        {
            throw new NotFoundException("Product", request.ProductId);
        }

        var updatedBy = _currentUser.Email ?? "system";

        product.Update(
            request.Name,
            request.Description,
            request.PointsRequired,
            request.Category,
            request.ImageUrl,
            updatedBy);

        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
