using System;

namespace eCommerce.Services.Interfaces;

public interface IService<TModel>
{
    public List<TModel> GetPaged()
}
