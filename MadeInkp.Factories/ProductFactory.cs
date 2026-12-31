using MadeInkp.Core.Interfaces;
using MadeInkp.Entities;

namespace MadeInkp.Factories;

public class ProductFactory : IProductFactory
{
    public Product Create(string name, decimal price, string imageUrl, int categoryId, int shopId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(price);

        return new Product
        {
            Name = name.Trim(),
            Price = price,
            ImageUrl = imageUrl,
            CategoryId = categoryId,
            ShopId = shopId
        };
    }
}
