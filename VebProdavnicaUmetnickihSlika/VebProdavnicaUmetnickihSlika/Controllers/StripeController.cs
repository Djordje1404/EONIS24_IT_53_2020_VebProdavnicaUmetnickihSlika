using AutoMapper.Configuration.Annotations;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Stripe;
using VebProdavnicaUmetnickihSlika.Data;
using VebProdavnicaUmetnickihSlika.Models;

namespace VebProdavnicaUmetnickihSlika.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StripeController : ControllerBase
    {
        private readonly ApplicationDBContext _context;

        public StripeController(ApplicationDBContext context)
        {
            _context = context;
        }

        [HttpPost("process-payment")]
        public async Task<IActionResult> ProcessPayment([FromBody] StripePaymentDto paymentDto)
        {
            var options = new ChargeCreateOptions
            {
                Amount = paymentDto.Amount,
                Currency = "usd",
                Description = "Order Payment",
                Source = paymentDto.Token
            };

            var service = new ChargeService();
            Charge charge = await service.CreateAsync(options);

            if (charge.Status == "succeeded")
            {
                // Koristimo customerId iz paymentDto
                var customerId = paymentDto.CustomerId;

                if (string.IsNullOrEmpty(customerId))
                {
                    return BadRequest(new { message = "Customer not found." });
                }

                // Kreiranje OrderHeader
                var orderHeader = new OrderHeader
                {
                    OrderId = Guid.NewGuid(),
                    AdminId = Guid.Parse("52436E2E-38B0-4F4B-9469-86B6E0F71F56"),
                    CustomerId = Guid.Parse(customerId),
                    OrderDate = DateTime.Now,
                    ShippingDate = DateTime.MinValue,
                    OrderTotal = paymentDto.Amount / 100, // Pretpostavljamo da je Amount u centima
                    OrderStatus = OrderStatusEnum.Approved,
                    PaymentMethod = PaymentMethodEnum.Card,
                    PaymentStatus = PaymentStatusEnum.Approved,
                    PaymentDate = DateTime.Now,
                    TrackingNumber = null,
                    Carrier = null,
                    PhoneNumber = paymentDto.PhoneNumber,
                    StreetAddress = paymentDto.StreetAddress,
                    City = paymentDto.City,
                    State = paymentDto.State,
                    PostalCode = paymentDto.PostalCode
                };

                _context.OrderHeaders.Add(orderHeader);
                await _context.SaveChangesAsync();

                // Kreiranje OrderDetails
                foreach (var detail in paymentDto.OrderDetails)
                {
                    var orderDetail = new OrderDetail
                    {
                        OrderDetailId = Guid.NewGuid(),
                        OrderId = orderHeader.OrderId,
                        ProductId = detail.ProductId,
                        Quantity = detail.Quantity,
                        // Dodajte ovde ostale potrebne podatke, kao što su cena, popusti, itd.
                    };

                    _context.OrderDetails.Add(orderDetail);
                }

                await _context.SaveChangesAsync();

                return Ok(new { message = "Payment successful and order created.", orderId = orderHeader.OrderId });
            }
            else
            {
                return BadRequest(new { message = "Payment failed." });
            }
        }
    }
}