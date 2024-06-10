using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Numerics;
using VebProdavnicaUmetnickihSlika.Data.Repositories.IRepository;
using VebProdavnicaUmetnickihSlika.Models;
using VebProdavnicaUmetnickihSlika.Models.Confirmation;
using static Sieve.Extensions.MethodInfoExtended;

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

        public IEnumerable<OrderDetail> GetOrderDetailsByOrderId(Guid orderId, string includeProperties = null)
        {
            IQueryable<OrderDetail> query = context.OrderDetails;

            if (!string.IsNullOrEmpty(includeProperties))
            {
                foreach (var includeProperty in includeProperties.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    query = query.Include(includeProperty);
                }
            }

            return query.Where(od => od.OrderId == orderId).ToList();
        }

        public IEnumerable<OrderDetail> FindOrderDetails(Guid? orderId, Guid? productId, int? quantity)
        {
            var orderDetails = context.OrderDetails.AsQueryable();

            if (!string.IsNullOrEmpty(orderId.ToString()))
            {
                orderDetails = orderDetails.Where(a => a.OrderId == orderId);
            }

            if (!string.IsNullOrEmpty(productId.ToString()))
            {
                orderDetails = orderDetails.Where(a => a.ProductId == productId);
            }

            if (!string.IsNullOrEmpty(quantity.ToString()))
            {
                orderDetails = orderDetails.Where(a => a.Quantity == quantity);
            }



            return orderDetails.ToList();
        }

        public IEnumerable<OrderDetail> GetAll(Expression<Func<OrderDetail, bool>>? filter = null, string? includeProperties = null)
        {
            IQueryable<OrderDetail> query = context.OrderDetails.AsQueryable();

            if (filter != null)
            {
                query = query.Where(filter);
            }

            if (includeProperties != null)
            {
                foreach (var includeProp in includeProperties.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    query = query.Include(includeProp);
                }
            }

            return query.ToList();
        }

        public OrderDetail GetOrderDetailById(Guid orderDetailId)
        {
            return context.OrderDetails.FirstOrDefault(e => e.OrderDetailId == orderDetailId);
        }

      

        public List<OrderDetail> GetOrderDetails(Guid? orderId)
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
