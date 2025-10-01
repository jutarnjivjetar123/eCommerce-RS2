using System;
using eCommerce.Models.SearchObjects;

namespace eCommerce.Services.Interfaces;

public interface ICRUDService<TModel, TSearch> : IService<TModel, TSearch> where TModel : class where TSearch : BaseSearchObject
{
    UserResponse
}
