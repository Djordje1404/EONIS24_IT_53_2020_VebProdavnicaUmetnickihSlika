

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
    }
}
