using System;
using System.Threading.Tasks;
using eCommerce.Models.SearchObjects;
using eCommerce.Services.Interfaces;
using MapsterMapper;

namespace eCommerce.Services;

public class BaseCRUDService<TModel, TSearch, TDbEntity, TInsert, TUpdate>(AppDbContext dbContext, IMapper mapper) : BaseService<TModel, TSearch, TDbEntity>(dbContext, mapper) where TModel : class where TSearch : BaseSearchObject where TDbEntity : class
{

    public BaseCRUDService(EProdajaContext context, IMapper mapper) : base(context, mapper)
    {
    }

    public TModel Insert(TInsert request)
    {



        TDbEntity entity = _mapper.Map<TDbEntity>(request);

        BeforeInsert(request, entity);

        _dbContext.Add(entity);
        _dbContext.SaveChanges();

        return _mapper.Map<TModel>(entity);
    }

    public virtual void BeforeInsert(TInsert request, TDbEntity entity)
    {

    }

    public async Task<TModel> Update(int id, TUpdate request)
    {
        var set = _dbContext.Set<TDbEntity>();

        var entity = set.Find(id);

        if (entity == null)
        {

        }

        _mapper.Map(entity, request);

        BeforeUpdate(request, entity);

        _dbContext.SaveChanges();

        return _mapper.Map<TModel>(entity);

    }

    public virtual void BeforeUpdate(TUpdate request, TDbEntity entity)
    {
    }
}
