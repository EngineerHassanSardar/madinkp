using MadeInkp.Core.Interfaces;
using MadeInkp.Entities;

namespace MadeInkp.Factories;

public class CategoryFactory : ICategoryFactory
{
    public Category Create(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        return new Category { Name = name.Trim() };
    }
}
