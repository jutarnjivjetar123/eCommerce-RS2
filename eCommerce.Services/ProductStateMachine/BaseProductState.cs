using System;
using eCommerce.Models;
using eCommerce.Models.Requests;

namespace eCommerce.Services.ProductStateMachine;

public class BaseProductState
{
    public virtual ProductResponse Insert(ProductInsertRequest request)
    {
        throw new Exception("Method not allowed");
    }

    public virtual ProductResponse Update(int id, ProductUpdateRequest request)
    {
        throw new Exception("Method not allowed");
    }

    public virtual ProductResponse Activate(int id)
    {
        throw new Exception("Method not allowed");
    }

    public virtual ProductResponse Hide(int id)
    {
        throw new Exception("Method not allowed");
    }

    // public BaseProductState CreateState(string stateName)
    // {
    //     switch (stateName.ToLower())
    //     {
    //         case "Initial":
    //             return 
    //     }
    //  }
}


//Initial -> Draft -> Active -> Hidden -> Active