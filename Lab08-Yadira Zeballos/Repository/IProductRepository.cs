using Lab08_Yadira_Zeballos.Models;
using Microsoft.EntityFrameworkCore;

namespace Lab08_Yadira_Zeballos.Repository;
public interface IProductRepository
{
    List<Product> GetProductsByPrice(decimal price);

    Product GetMostExpensive();

    decimal Average();

    List<Product> GetWithoutDescription();
}