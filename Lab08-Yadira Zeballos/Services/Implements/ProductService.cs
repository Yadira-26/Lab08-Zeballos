using Lab08_Yadira_Zeballos.Models;
using Lab08_Yadira_Zeballos.Repository;
using Lab08_Yadira_Zeballos.Services.Implements;

namespace Lab08_Yadira_Zeballos.Services.Implements
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repo;

        public ProductService(IProductRepository repo)
        {
            _repo = repo;
        }

        // EJERCICIO 2
        public List<Product> GetProductsByPrice(decimal price)
        {
            return _repo.GetProductsByPrice(price);
        }

        // EJERCICIO 5
        public Product GetMostExpensive()
        {
            return _repo.GetMostExpensive();
        }

        // EJERCICIO 7
        public decimal GetAveragePrice()
        {
            return _repo.Average();
        }

        // EJERCICIO 8
        public List<Product> GetWithoutDescription()
        {
            return _repo.GetWithoutDescription();
        }
    }
}