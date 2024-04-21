using VebProdavnicaUmetnickihSlika.Models;
using VebProdavnicaUmetnickihSlika.Models.Confirmation;

namespace VebProdavnicaUmetnickihSlika.Data.Repositories.IRepository
{
    public interface IOrderDetailRepository
    {
        List<OrderDetail> GetOrderDetails();

        OrderDetail GetOrderDetailById(Guid orderDetailId);

        OrderDetailConfirmation CreateOrderDetail(OrderDetail orderDetail);

        void UpdateOrderDetail(OrderDetail orderDetail);

        void DeleteOrderDetail(Guid orderDetailId);

        bool SaveChanges();

        IEnumerable<OrderDetail> FindOrderDetails(Guid? orderId, Guid? productId, int? quantity);

    }
}
