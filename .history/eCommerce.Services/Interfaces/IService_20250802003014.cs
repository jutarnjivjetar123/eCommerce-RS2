using System;
using eCommerce.Models.SearchObjects;

namespace eCommerce.Services.Interfaces;

public interface IService<TModel, TSearch> where TSearch : Base
{
    public List<TModel> GetPaged(TSearch search);
}
