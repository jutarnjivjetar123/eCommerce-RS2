using System;
using Microsoft.Identity.Client;

namespace eCommerce.Models.Entities;

public abstract class BaseEntityClass
{
    public long CreatedAt { get; set; }
    public long? UpdatedAt { get; set; }
}
