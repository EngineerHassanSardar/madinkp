using MadeInkp.Core.Interfaces;
using MadeInkp.Entities;

namespace MadeInkp.Factories;

public class ShopFactory : IShopFactory
{
    public Shop Create(string name, string city)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(city);

        return new Shop { Name = name.Trim(), City = city.Trim() };
    }
}
