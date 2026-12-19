namespace Proxy;

public interface IProductService
{
    decimal GetPrice(string product);
    void SetPrice(string product, decimal price);
    void DeleteProduct(string product);
}