using AGDataRewards.Application.Common.Models;
using MediatR;

namespace AGDataRewards.Application.Products.Commands.UpdateProductStock;

public record UpdateProductStockCommand : IRequest<Result>
{
    public Guid ProductId { get; init; }
    public int StockQuantity { get; init; }
}
