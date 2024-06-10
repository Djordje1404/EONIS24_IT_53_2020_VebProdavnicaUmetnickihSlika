

using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using VebProdavnicaUmetnickihSlika.Models;
using VebProdavnicaUmetnickihSlika.Models.Confirmation;
using static Sieve.Extensions.MethodInfoExtended;

namespace VebProdavnicaUmetnickihSlika.Data.Repositories.IRepository
{
    public interface IOrderHeaderRepository
    {
        List<OrderHeader> GetOrderHeaders();

        OrderHeader GetOrderHeaderById(Guid orderId, string? includeProperties = null);

        IEnumerable<OrderHeader> GetOrderHeadersByStatus(OrderStatusEnum status, string includeProperties = null);

        OrderHeaderConfirmation CreateOrderHeader(OrderHeader orderHeader);

        void UpdateOrderHeader(OrderHeader orderHeader);

        void DeleteOrderHeader(Guid orderId);

        bool SaveChanges();

        IEnumerable<OrderHeader> FindOrderHeaders(Guid? adminId, Guid? customerId, DateTime? orderDate, DateTime? shippingDate, 
                                                decimal? orderTotal, OrderStatusEnum? orderStatus, PaymentMethodEnum? paymentMethod, 
                                                PaymentStatusEnum? paymentStatus, DateTime? paymentDate, String? trackingNumber, String? carrier, 
                                                String? phone, String? street, String? city, String? state);

        List<OrderHeader> GetOrderHeadersByCustomerId(Guid customerId, string? includeProperties = null);

        OrderHeader GetFirstOrDefault(Expression<Func<OrderHeader, bool>> filter, string? includeProperties = null);

        IEnumerable<OrderHeader> GetAll(Expression<Func<OrderHeader, bool>>? filter = null, string? includeProperties = null);

        Task<OrderHeader> GetOrderHeaderByIdAsync(Guid orderId);

        Task SaveChangesAsync();
    }
}
