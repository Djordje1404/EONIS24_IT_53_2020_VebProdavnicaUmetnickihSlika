using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Sieve.Extensions;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using VebProdavnicaUmetnickihSlika.Data.Repositories.IRepository;
using VebProdavnicaUmetnickihSlika.Models;
using VebProdavnicaUmetnickihSlika.Models.Confirmation;
using static Sieve.Extensions.MethodInfoExtended;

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

        public IEnumerable<OrderHeader> GetOrderHeadersByStatus(OrderStatusEnum status, string includeProperties = null)
        {
            IQueryable<OrderHeader> query = context.OrderHeaders;

            if (!string.IsNullOrEmpty(includeProperties))
            {
                foreach (var includeProperty in includeProperties.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    query = query.Include(includeProperty);
                }
            }

            return query.Where(oh => oh.OrderStatus == status).ToList();
        }

        public IEnumerable<OrderHeader> FindOrderHeaders(Guid? adminId, Guid? customerId, DateTime? orderDate, 
            DateTime? shippingDate, decimal? orderTotal, OrderStatusEnum? orderStatus, PaymentMethodEnum? paymentMethod, 
            PaymentStatusEnum? paymentStatus, DateTime? paymentDate, string? trackingNumber, string? carrier, 
            string? phone, string? street, string? city, string? state)
        {
            var orderHeaders = context.OrderHeaders.AsQueryable();

            if (!string.IsNullOrEmpty(adminId.ToString()))
            {
                orderHeaders = orderHeaders.Where(a => a.AdminId == adminId);
            }

            if (!string.IsNullOrEmpty(customerId.ToString()))
            {
                orderHeaders = orderHeaders.Where(a => a.CustomerId == customerId);
            }

            if (!string.IsNullOrEmpty(orderDate.ToString()))
            {
                orderHeaders = orderHeaders.Where(a => a.OrderDate == orderDate);
            }

            if (!string.IsNullOrEmpty(shippingDate.ToString()))
            {
                orderHeaders = orderHeaders.Where(a => a.ShippingDate == shippingDate);
            }

            if (!string.IsNullOrEmpty(orderTotal.ToString()))
            {
                orderHeaders = orderHeaders.Where(a => a.OrderTotal == orderTotal);
            }

            if (!string.IsNullOrEmpty(orderStatus.ToString()))
            {
                orderHeaders = orderHeaders.Where(a => a.OrderStatus == orderStatus);
            }

            if (!string.IsNullOrEmpty(paymentMethod.ToString()))
            {
                orderHeaders = orderHeaders.Where(a => a.PaymentMethod == paymentMethod);
            }

            if (!string.IsNullOrEmpty(paymentStatus.ToString()))
            {
                orderHeaders = orderHeaders.Where(a => a.PaymentStatus == paymentStatus);
            }

            if (!string.IsNullOrEmpty(paymentDate.ToString()))
            {
                orderHeaders = orderHeaders.Where(a => a.PaymentDate == paymentDate);
            }

            if (!string.IsNullOrEmpty(trackingNumber))
            {
                orderHeaders = orderHeaders.Where(a => a.TrackingNumber == trackingNumber);
            }

            if (!string.IsNullOrEmpty(carrier))
            {
                orderHeaders = orderHeaders.Where(a => a.Carrier == carrier);
            }

            if (!string.IsNullOrEmpty(phone))
            {
                orderHeaders = orderHeaders.Where(a => a.PhoneNumber == phone);
            }

            if (!string.IsNullOrEmpty(street))
            {
                orderHeaders = orderHeaders.Where(a => a.StreetAddress == street);
            }

            if (!string.IsNullOrEmpty(city))
            {
                orderHeaders = orderHeaders.Where(a => a.City == city);
            }

            if (!string.IsNullOrEmpty(state))
            {
                orderHeaders = orderHeaders.Where(a => a.State == state);
            }

            return orderHeaders.ToList();
        }

        public IEnumerable<OrderHeader> GetAll(Expression<Func<OrderHeader, bool>>? filter = null, string? includeProperties = null)
        {
            IQueryable<OrderHeader> query = context.OrderHeaders.AsQueryable();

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

        public OrderHeader GetFirstOrDefault(Expression<Func<OrderHeader, bool>> filter, string? includeProperties = null)
        {
            IQueryable<OrderHeader> query;

            query = context.Set<OrderHeader>();
            if (includeProperties != null)
            {
                foreach (var includeProp in includeProperties.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    query = query.Include(includeProp);
                }
            }

            return query.Where(filter).FirstOrDefault();
        }

        public OrderHeader GetOrderHeaderById(Guid orderId, string? includeProperties = null)
        {
            IQueryable<OrderHeader> query = context.OrderHeaders;

            if (!string.IsNullOrEmpty(includeProperties))
            {
                foreach (var includeProp in includeProperties.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    query = query.Include(includeProp);
                }
            }

            return query.FirstOrDefault(e => e.OrderId == orderId);
        }

        public List<OrderHeader> GetOrderHeaders()
        {
            return context.OrderHeaders.ToList();
        }

        public List<OrderHeader> GetOrderHeadersByCustomerId(Guid customerId)
        {
            return context.OrderHeaders.Where(c => c.CustomerId == customerId).ToList();
        }

        public List<OrderHeader> GetOrderHeadersByCustomerId(Guid customerId, string? includeProperties = null)
        {
            IQueryable<OrderHeader> query = context.OrderHeaders.Where(c => c.CustomerId == customerId);

            if (includeProperties != null)
            {
                foreach (var includeProp in includeProperties.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    query = query.Include(includeProp);
                }
            }

            return query.ToList();
        }

        public async Task<OrderHeader> GetOrderHeaderByIdAsync(Guid orderId)
        {
            return await context.OrderHeaders.FindAsync(orderId);
        }

        public async Task SaveChangesAsync()
        {
            await context.SaveChangesAsync();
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
