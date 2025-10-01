using System;
using eCommerce.Models;
using eCommerce.Models.Requests;

namespace eCommerce.Services.ProductStateMachine;

public class InitialProductState : BaseProductState
{
    public InitialProductState(
        
    )
    {
    }

    public override ProductResponse Insert(ProductInsertRequest request)
    {
        return base.Insert(request);
    }
}
