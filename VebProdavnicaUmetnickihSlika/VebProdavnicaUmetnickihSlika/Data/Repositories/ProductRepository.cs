using AutoMapper;
using VebProdavnicaUmetnickihSlika.Data.Repositories.IRepository;
using VebProdavnicaUmetnickihSlika.Models;
using VebProdavnicaUmetnickihSlika.Models.Confirmation;

namespace VebProdavnicaUmetnickihSlika.Data.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly ApplicationDBContext context;
        private readonly IMapper mapper;

        public ProductRepository(ApplicationDBContext context, IMapper mapper)
        {
            this.context = context;
            this.mapper = mapper;
        }

        public ProductConfirmation CreateProduct(Product product)
        {
            var createdProduct = context.Add(product);
            return mapper.Map<ProductConfirmation>(createdProduct.Entity);
        }

        public void DeleteProduct(Guid productId)
        {
            var product = GetProductById(productId);
            context.Remove(product);
        }

        public Product GetProductById(Guid productId)
        {
            return context.Products.FirstOrDefault(e => e.ProductId == productId);
        }

        public List<Product> GetProducts()
        {
            return context.Products.ToList();
        }

        public bool SaveChanges()
        {
            return context.SaveChanges() > 0;
        }

        public void UpdateProduct(Product product)
        {

        }
    }
}
