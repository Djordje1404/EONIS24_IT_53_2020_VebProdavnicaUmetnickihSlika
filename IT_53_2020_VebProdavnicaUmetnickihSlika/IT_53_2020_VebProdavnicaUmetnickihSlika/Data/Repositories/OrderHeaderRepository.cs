using IT_53_2020_VebProdavnicaUmetnickihSlika.Data.Repositories.IRepository;
using IT_53_2020_VebProdavnicaUmetnickihSlika.Models;

namespace IT_53_2020_VebProdavnicaUmetnickihSlika.Data.Repositories
{
    public class OrderHeaderRepository : Repository<OrderHeader>, IOrderHeaderRepository
    {
        private ApplicationDBContext _dbContext;
        
        public OrderHeaderRepository(ApplicationDBContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public void Update(OrderHeader obj)
        {
            _dbContext.Orders.Update(obj);
        }

        public void UpdateStatus (int id, string orderStatus, string? paymentStatus = null)
        {
            var orderFromDb = _dbContext.Orders.FirstOrDefault(u => u.OrderId == id);
            orderFromDb.PaymentDate = DateTime.Now;
            if(orderFromDb != null)
            {
                orderFromDb.OrderStatus = orderStatus;
                if(paymentStatus != null)
                {
                    orderFromDb.PaymentStatus = paymentStatus;
                }
            }
        }

        //public void UpdateStripePaymentID(int id, string sessionId, string paymentItentId)
        //{
        //    var orderFromDb = _dbContext.Orders.FirstOrDefault(u => u.OrderId == id);

        //    orderFromDb.SessionId = sessionId;
        //    orderFromDb.PaymentIntentId = paymentItentId;
        //}
    }
}
