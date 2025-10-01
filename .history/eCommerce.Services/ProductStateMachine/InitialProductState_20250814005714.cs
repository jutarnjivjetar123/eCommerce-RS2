using System;
using eCommerce.Models;
using eCommerce.Models.Requests;

namespace eCommerce.Services.ProductStateMachine;

public class InitialProductState : BaseProductState
{
    public InitialProductState(
        AppDbContext dbContext,
        
    )
    {
    }

    public override ProductResponse Insert(ProductInsertRequest request)
    {
        return base.Insert(request);
    }
}
