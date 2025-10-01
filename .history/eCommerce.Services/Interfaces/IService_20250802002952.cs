using System;
using eCommerce.Models.SearchObjects;

namespace eCommerce.Services.Interfaces;

public interface IService<TModel>
{
    public List<TModel> GetPaged(TSearch)
}
