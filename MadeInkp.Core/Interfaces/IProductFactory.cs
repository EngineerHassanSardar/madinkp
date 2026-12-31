using MadeInkp.Entities;

namespace MadeInkp.Core.Interfaces;

public interface IProductFactory
{
    Product Create(string name, decimal price, string imageUrl, int categoryId, int shopId);
}
