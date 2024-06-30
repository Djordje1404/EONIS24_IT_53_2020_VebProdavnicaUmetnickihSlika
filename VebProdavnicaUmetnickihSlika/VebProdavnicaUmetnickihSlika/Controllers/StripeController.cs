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

        [HttpPost("create-payment-intent")]
        public async Task<IActionResult> CreatePaymentIntent([FromBody] StripePaymentDto paymentDto)
        {
            var orderId = paymentDto.OrderDetails.First().OrderId.ToString();

            var options = new PaymentIntentCreateOptions
            {
                Amount = paymentDto.Amount * 100,
                Currency = "usd",
                PaymentMethodTypes = new List<string> { "card" },
                Metadata = new Dictionary<string, string>
        {
            { "OrderId", orderId }
        }
            };

            var service = new PaymentIntentService();
            var paymentIntent = await service.CreateAsync(options);

            return Ok(new { id = paymentIntent.Id, clientSecret = paymentIntent.ClientSecret });
        }


        [HttpPost("process-payment")]
        public async Task<IActionResult> ProcessPayment([FromBody] StripePaymentDto paymentDto)
        {
            // Pretpostavljamo da svi OrderDetails dele isti OrderId
            var orderId = paymentDto.OrderDetails.First().OrderId.ToString();

            var options = new ChargeCreateOptions
            {
                Amount = paymentDto.Amount * 100,
                Currency = "usd",
                Description = "Order Payment",
                Source = paymentDto.Token,
                Metadata = new Dictionary<string, string>
                {
                    { "OrderId", orderId }
                }
            };

            var service = new ChargeService();
            Charge charge = await service.CreateAsync(options);

            if (charge.Status == "succeeded")
            {
                return Ok(new { message = "Payment successful.", paymentIntentId = paymentDto.PaymentIntentId });
            }
            else
            {
                return BadRequest(new { message = "Payment failed." });
            }
        }
    }
}