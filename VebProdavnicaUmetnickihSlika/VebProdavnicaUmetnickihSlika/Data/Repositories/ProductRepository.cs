using AutoMapper;
using Microsoft.IdentityModel.Tokens;
using System.IO;
using System.Numerics;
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

        public IEnumerable<Product> FindProducts(string? name, string? code, string? technique, int? stock, Guid? artPeriodId, 
                                                 Guid? coverTypeId, Guid? artistId)
        {
            var products = context.Products.AsQueryable();

            if (!string.IsNullOrEmpty(name))
            {
                products = products.Where(a => a.ProductName == name);
            }

            if (!string.IsNullOrEmpty(code))
            {
                products = products.Where(a => a.Code == code);
            }

            if (!string.IsNullOrEmpty(technique))
            {
                products = products.Where(a => a.Technique == technique);
            }

            if (!string.IsNullOrEmpty(stock.ToString()))
            {
                products = products.Where(a => a.QuantityOnStock == stock);
            }

            if (!string.IsNullOrEmpty(artPeriodId.ToString()))
            {
                products = products.Where(a => a.ArtPeriodId == artPeriodId);
            }

            if (!string.IsNullOrEmpty(coverTypeId.ToString()))
            {
                products = products.Where(a => a.CoverTypeId == coverTypeId);
            }

            if (!string.IsNullOrEmpty(artistId.ToString()))
            {
                products = products.Where(a => a.ArtistId == artistId);
            }

            return products.ToList();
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
