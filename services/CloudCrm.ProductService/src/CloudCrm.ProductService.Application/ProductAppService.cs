using CloudCrm.ProductService.Domain;

namespace CloudCrm.ProductService.Application;

public class ProductAppService
{
    public Product Create(string name, decimal price) => new(name, price);
}
