using AutoMapper;
using Microsoft.EntityFrameworkCore;
using VebProdavnicaUmetnickihSlika.Data.Repositories.IRepository;
using VebProdavnicaUmetnickihSlika.Models;
using VebProdavnicaUmetnickihSlika.Models.Confirmation;

namespace VebProdavnicaUmetnickihSlika.Data.Repositories
{
    public class OrderHeaderRepository : IOrderHeaderRepository
    {
        private readonly ApplicationDBContext context;
        private readonly IMapper mapper;

        public OrderHeaderRepository(ApplicationDBContext context, IMapper mapper)
        {
            this.context = context;
            this.mapper = mapper;
        }

        public OrderHeaderConfirmation CreateOrderHeader(OrderHeader orderHeader)
        {
            var createdOrderHeader = context.Add(orderHeader);
            return mapper.Map<OrderHeaderConfirmation>(createdOrderHeader.Entity);
        }

        public void DeleteOrderHeader(Guid orderId)
        {
            var orderHeader = GetOrderHeaderById(orderId);
            context.Remove(orderHeader);
        }

        public OrderHeader GetOrderHeaderById(Guid orderId)
        {
            return context.OrderHeaders.FirstOrDefault(e => e.OrderId == orderId);
        }

        public List<OrderHeader> GetOrderHeaders()
        {
            return context.OrderHeaders.ToList();
        }

        public bool SaveChanges()
        {
            return context.SaveChanges() > 0;
        }

        public void UpdateOrderHeader(OrderHeader orderHeader)
        {

        }
    }
}
