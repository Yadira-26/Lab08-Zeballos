using Lab08_Yadira_Zeballos.Models;

namespace Lab08_Yadira_Zeballos.Services;

public interface IProductService
{
    List<Product> GetProductsByPrice(decimal price);
    Product GetMostExpensive();
    decimal GetAveragePrice();
    List<Product> GetWithoutDescription();
}