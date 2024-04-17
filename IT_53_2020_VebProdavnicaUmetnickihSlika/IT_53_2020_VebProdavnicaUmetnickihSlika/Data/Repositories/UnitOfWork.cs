using IT_53_2020_VebProdavnicaUmetnickihSlika.Data.Repositories.IRepository;
using IT_53_2020_VebProdavnicaUmetnickihSlika.Models;

namespace IT_53_2020_VebProdavnicaUmetnickihSlika.Data.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private ApplicationDBContext _dbContext;

        public UnitOfWork(ApplicationDBContext dbContext)
        {
            _dbContext = dbContext;
            Admin = new AdminRepository(_dbContext);
            Customer = new CustomerRepository(_dbContext);
            ArtPeriod = new ArtPeriodRepository(_dbContext);
            CoverType = new CoverTypeRepository(_dbContext);
            Customer = new CustomerRepository(_dbContext);
            Employee = new EmployeeRepository(_dbContext);
            OrderDetail = new OrderDetailRepository(_dbContext);
            OrderHeader = new OrderHeaderRepository(_dbContext);
            Product = new ProductRepository(_dbContext);



        }

        public IAdminRepository Admin { get; private set; }

        public IArtistRepository Artist { get; private set; }

        public IArtPeriodRepository ArtPeriod { get; private set; }

        public ICoverTypeRepository CoverType { get; private set; }

        public ICustomerRepository Customer { get; private set; }

        public IEmployeeRepository Employee { get; private set; }

        public IOrderDetailRepository OrderDetail { get; private set; }

        public IOrderHeaderRepository OrderHeader { get; private set; }

        public IProductRepository Product { get; private set; }

        public void Save()
        {
            _dbContext.SaveChanges();
        }
    }
}
