using System;

namespace eCommerce.Services.Interfaces;

public interface ICRUDService<TModel, TSearch> : IService<TModel, TSearch> where TModel : class where TSearch : Base
{

}
