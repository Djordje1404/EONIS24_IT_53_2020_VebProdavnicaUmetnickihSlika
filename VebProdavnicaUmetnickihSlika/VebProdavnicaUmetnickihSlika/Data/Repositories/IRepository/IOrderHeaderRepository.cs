

using VebProdavnicaUmetnickihSlika.Models;
using VebProdavnicaUmetnickihSlika.Models.Confirmation;

namespace VebProdavnicaUmetnickihSlika.Data.Repositories.IRepository
{
    public interface IOrderHeaderRepository
    {
        List<OrderHeader> GetOrderHeaders();

        OrderHeader GetOrderHeaderById(Guid orderId);

        OrderHeaderConfirmation CreateOrderHeader(OrderHeader orderHeader);

        void UpdateOrderHeader(OrderHeader orderHeader);

        void DeleteOrderHeader(Guid orderId);

        bool SaveChanges();

        IEnumerable<OrderHeader> FindOrderHeaders(Guid? adminId, Guid? customerId, DateTime? orderDate, DateTime? shippingDate, 
                                                decimal? orderTotal, OrderStatusEnum? orderStatus, PaymentMethodEnum? paymentMethod, 
                                                PaymentStatusEnum? paymentStatus, DateTime? paymentDate, String? trackingNumber, String? carrier, 
                                                String? phone, String? street, String? city, String? state);
    }
}
