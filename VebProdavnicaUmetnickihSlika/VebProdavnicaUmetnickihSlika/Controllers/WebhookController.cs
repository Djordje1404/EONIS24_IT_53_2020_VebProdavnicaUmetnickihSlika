using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Stripe;
using System.IO;
using System.Threading.Tasks;
using VebProdavnicaUmetnickihSlika.Data;
using VebProdavnicaUmetnickihSlika.Models;

namespace VebProdavnicaUmetnickihSlika.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WebhookController : ControllerBase
    {
        private readonly ILogger<WebhookController> _logger;
        private readonly ApplicationDBContext _context;

        public WebhookController(ILogger<WebhookController> logger, ApplicationDBContext context)
        {
            _logger = logger;
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> Index()
        {
            var json = await new StreamReader(HttpContext.Request.Body).ReadToEndAsync();
            const string endpointSecret = "whsec_14ea8bdba5d545cd3a5be04e0416018a0ae86e47b5853fc65edf71bc35e30e64";

            Event stripeEvent = null;

            try
            {
                stripeEvent = EventUtility.ConstructEvent(json, Request.Headers["Stripe-Signature"], endpointSecret, throwOnApiVersionMismatch: false);
                _logger.LogInformation("Stripe event parsed successfully: {0}", stripeEvent.Type);
                _logger.LogInformation("Event Data: {0}", json);

                switch (stripeEvent.Type)
                {
                    case Events.PaymentIntentSucceeded:
                        var paymentIntent = stripeEvent.Data.Object as PaymentIntent;
                        _logger.LogInformation("PaymentIntentSucceeded: {0}", paymentIntent?.Id);
                        if (paymentIntent != null && paymentIntent.Metadata.TryGetValue("OrderId", out var orderId))
                        {
                            await UpdateOrderStatus(Guid.Parse(orderId), OrderStatusEnum.Approved);
                        }
                        break;

                    case Events.PaymentIntentPaymentFailed:
                        var paymentFailedIntent = stripeEvent.Data.Object as PaymentIntent;
                        _logger.LogInformation("PaymentIntentPaymentFailed: {0}", paymentFailedIntent?.Id);
                        if (paymentFailedIntent != null && paymentFailedIntent.Metadata.TryGetValue("OrderId", out var failedOrderId))
                        {
                            await UpdateOrderStatus(Guid.Parse(failedOrderId), OrderStatusEnum.Cancelled);
                        }
                        break;

                    case Events.ChargeSucceeded:
                        var charge = stripeEvent.Data.Object as Charge;
                        if (charge != null && charge.Metadata.TryGetValue("OrderId", out var chargeOrderId))
                        {
                            _logger.LogInformation("ChargeSucceeded: {0}", chargeOrderId);
                            await UpdateOrderStatus(Guid.Parse(chargeOrderId), OrderStatusEnum.Approved);
                        }
                        else
                        {
                            _logger.LogWarning("ChargeSucceeded event received without OrderId.");
                        }
                        break;

                    default:
                        _logger.LogInformation("Unhandled event type: {0}", stripeEvent.Type);
                        break;
                }

                return Ok();
            }
            catch (StripeException e)
            {
                _logger.LogError("StripeException while processing webhook: {0}", e.Message);
                return BadRequest();
            }
            catch (Exception e)
            {
                _logger.LogError(e, "Error processing webhook");
                return BadRequest();
            }
        }

        private async Task UpdateOrderStatus(Guid orderId, OrderStatusEnum status)
        {
            if (orderId == Guid.Empty)
            {
                _logger.LogWarning("OrderId is null or empty.");
                return;
            }

            _logger.LogInformation("Updating order status for OrderId: {0}", orderId);

            var orderHeader = await _context.OrderHeaders.FirstOrDefaultAsync(o => o.OrderId == orderId);

            if (orderHeader != null)
            {
                _logger.LogInformation("Order found. Updating status to {0}", status);
                orderHeader.OrderStatus = status;
                _context.OrderHeaders.Update(orderHeader);
                await _context.SaveChangesAsync();
                _logger.LogInformation("Order status updated to {0} for OrderId: {1}", status, orderId);
            }
            else
            {
                _logger.LogWarning("Order not found for OrderId: {0}", orderId);
            }
        }
        

    }
}
