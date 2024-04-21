using AutoMapper;
using VebProdavnicaUmetnickihSlika.Data.Repositories.IRepository;
using VebProdavnicaUmetnickihSlika.Models;
using VebProdavnicaUmetnickihSlika.Models.Confirmation;

namespace VebProdavnicaUmetnickihSlika.Data.Repositories
{
    public class OrderDetailRepository : IOrderDetailRepository
    {
        private readonly ApplicationDBContext context;
        private readonly IMapper mapper;

        public OrderDetailRepository(ApplicationDBContext context, IMapper mapper)
        {
            this.context = context;
            this.mapper = mapper;
        }

        public OrderDetailConfirmation CreateOrderDetail(OrderDetail orderDetail)
        {
            var createdOrderDetail = context.Add(orderDetail);
            return mapper.Map<OrderDetailConfirmation>(createdOrderDetail.Entity);
        }

        public void DeleteOrderDetail(Guid orderDetailId)
        {
            var orderDetail = GetOrderDetailById(orderDetailId);
            context.Remove(orderDetail);
        }

        public OrderDetail GetOrderDetailById(Guid orderDetailId)
        {
            return context.OrderDetails.FirstOrDefault(e => e.OrderDetailId == orderDetailId);
        }

        public List<OrderDetail> GetOrderDetails()
        {
            return context.OrderDetails.ToList();
        }

        public bool SaveChanges()
        {
            return context.SaveChanges() > 0;
        }

        public void UpdateOrderDetail(OrderDetail orderDetail)
        {

        }
    }
}
