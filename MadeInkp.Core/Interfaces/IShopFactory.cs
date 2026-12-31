using MadeInkp.Entities;

namespace MadeInkp.Core.Interfaces;

public interface IShopFactory
{
    Shop Create(string name, string city);
}
