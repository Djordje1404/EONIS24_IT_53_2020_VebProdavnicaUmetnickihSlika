namespace IT_53_2020_VebProdavnicaUmetnickihSlika.Data.Repositories.IRepository
{
    public interface IUnitOfWork
    {
        IAdminRepository Admin { get; }
        IArtistRepository Artist { get; }
        IArtPeriodRepository ArtPeriod { get; }
        ICoverTypeRepository CoverType { get; }
        ICustomerRepository Customer { get; }
        IEmployeeRepository Employee { get; }
        IOrderDetailRepository OrderDetail { get; }
        IOrderHeaderRepository OrderHeader { get; }
        IProductRepository Product { get; }

        void Save();
    }
}
