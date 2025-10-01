using System;
using eCommerce.Models;
using eCommerce.Models.Entities;
using eCommerce.Models.Requests;
using MapsterMapper;

namespace eCommerce.Services.ProductStateMachine;

public class InitialProductState : BaseProductState
{
    private readonly AppDbContext _dbContext;
    private readonly IMapper _mapper;

    public InitialProductState(
        AppDbContext dbContext,
        IMapper mapper
    )
    {
        _dbContext = dbContext;
        _mapper = mapper;
    }

    public override ProductResponse Insert(ProductInsertRequest request)
    {
        var set = _dbContext.Set<Product>();

        var entity = _mapper.Map<Product>(request);
        entity.StateMachine = "draft";

        set.Add(entity);
        _dbContext.SaveChanges();

        return _mapper.Map<ProductResponse>(entity);
    }

    override 
}

//Initial -> Draft -> Active -> Hidden -> Active
