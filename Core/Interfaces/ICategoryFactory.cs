using MadeInkp.Entities;

namespace MadeInkp.Core.Interfaces;

public interface ICategoryFactory
{
    Category Create(string name);
}
