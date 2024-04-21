using VebProdavnicaUmetnickihSlika.Models;
using VebProdavnicaUmetnickihSlika.Models.Confirmation;

namespace VebProdavnicaUmetnickihSlika.Data.Repositories.IRepository
{
    public interface IProductRepository
    {
        List<Product> GetProducts();

        Product GetProductById(Guid productId);

        ProductConfirmation CreateProduct(Product product);

        void UpdateProduct(Product product);

        void DeleteProduct(Guid productId);

        bool SaveChanges();

        IEnumerable<Product> FindProducts(String? name, String? code, String? technique, int? stock, Guid? artPeriodId, Guid? coverTypeId, Guid? artistId );
    }
}
