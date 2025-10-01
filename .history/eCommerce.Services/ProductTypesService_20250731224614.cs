using System;
using MapsterMapper;

namespace eCommerce.Services;

public class ProductTypesService(AppDbContext dbContext, IMapper mapper) : IProductTypesService
{

}
