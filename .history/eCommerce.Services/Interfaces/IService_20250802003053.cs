using System;
using eCommerce.Models.SearchObjects;

namespace eCommerce.Services.Interfaces;

public interface IService<TModel, TSearch> where TSearch : BaseSearchObject
{
    public List<TModel> GetPaged(TSearch search);
    public TModel GetById(int id);
}
