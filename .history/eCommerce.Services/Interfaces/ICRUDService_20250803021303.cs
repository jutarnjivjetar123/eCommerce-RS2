using System;
using eCommerce.Models;
using eCommerce.Models.SearchObjects;

namespace eCommerce.Services.Interfaces;

public interface ICRUDService<TModel, TSearch, TInsert, TUpdate> : IService<TModel, TSearch> where TModel : class where TSearch : BaseSearchObject
{
    TModel Insert(TInsert insertRequest);
    TModel Update(TUpdate updateRequest);
}
