using MediatR;

namespace AGDataRewards.Application.Products.Queries.GetProductById;

public record GetProductByIdQuery(Guid ProductId) : IRequest<ProductDto?>;
