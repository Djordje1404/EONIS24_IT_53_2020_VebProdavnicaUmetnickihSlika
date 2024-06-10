using System.Linq.Expressions;
using VebProdavnicaUmetnickihSlika.Models;
using VebProdavnicaUmetnickihSlika.Models.Confirmation;

namespace VebProdavnicaUmetnickihSlika.Data.Repositories.IRepository
{
    public interface IOrderDetailRepository
    {
        List<OrderDetail> GetOrderDetails(Guid? orderId);

        OrderDetail GetOrderDetailById(Guid orderDetailId);


        IEnumerable<OrderDetail> GetOrderDetailsByOrderId(Guid orderId, string includeProperties = null);

        OrderDetailConfirmation CreateOrderDetail(OrderDetail orderDetail);

        void UpdateOrderDetail(OrderDetail orderDetail);

        void DeleteOrderDetail(Guid orderDetailId);

        bool SaveChanges();

        IEnumerable<OrderDetail> FindOrderDetails(Guid? orderId, Guid? productId, int? quantity);

        IEnumerable<OrderDetail> GetAll(Expression<Func<OrderDetail, bool>>? filter=null, string? includeProperties = null);

    }
}
