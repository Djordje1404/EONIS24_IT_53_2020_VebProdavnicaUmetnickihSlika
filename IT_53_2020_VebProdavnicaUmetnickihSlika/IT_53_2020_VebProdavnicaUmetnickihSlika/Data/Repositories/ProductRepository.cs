using IT_53_2020_VebProdavnicaUmetnickihSlika.Data.Repositories.IRepository;
using IT_53_2020_VebProdavnicaUmetnickihSlika.Models;

namespace IT_53_2020_VebProdavnicaUmetnickihSlika.Data.Repositories
{
    public class ProductRepository : Repository<Product>, IProductRepository
    {
        private ApplicationDBContext _dbContext;

        public ProductRepository(ApplicationDBContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public void Update(Product obj)
        {
            var objFromDb = _dbContext.Products.FirstOrDefault(x => x.ProductId == obj.ProductId);
            if (objFromDb != null)
            {
                objFromDb.ProductName = obj.ProductName;
                objFromDb.Code = obj.Code;
                objFromDb.Description = obj.Description;
                objFromDb.ListPrice = obj.ListPrice;
                objFromDb.Price = obj.Price;
                objFromDb.Price5 = obj.Price5;
                objFromDb.Price10 = obj.Price10;
                objFromDb.Technique = obj.Technique;
                objFromDb.ArtistId = obj.ArtistId;
                objFromDb.ArtPeriodId = obj.ArtPeriodId;
                objFromDb.CoverTypeId = obj.CoverTypeId;
            }
        }
    }
}
