using System;
using eCommerce.Models;
using eCommerce.Models.Requests;
using MapsterMapper;

namespace eCommerce.Services.ProductStateMachine;

public class InitialProductState : BaseProductState
{
    
    public InitialProductState(
        AppDbContext dbContext,
        IMapper mapper
    )
    {
    }

    public override ProductResponse Insert(ProductInsertRequest request)
    {
        return base.Insert(request);
    }
}
