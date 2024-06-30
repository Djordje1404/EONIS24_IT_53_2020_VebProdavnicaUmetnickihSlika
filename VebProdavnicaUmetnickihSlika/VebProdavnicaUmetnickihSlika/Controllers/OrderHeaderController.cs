using AutoMapper;
using VebProdavnicaUmetnickihSlika.Data.Repositories.IRepository;
using VebProdavnicaUmetnickihSlika.Models;
using VebProdavnicaUmetnickihSlika.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using VebProdavnicaUmetnickihSlika.Models.Confirmation;
using VebProdavnicaUmetnickihSlika.Models.DTO;
using VebProdavnicaUmetnickihSlika.Data.Repositories;
using Sieve.Services;
using Sieve.Models;
using VebProdavnicaUmetnickihSlika.Models.ViewModels;
using Microsoft.EntityFrameworkCore;
using VebProdavnicaUmetnickihSlika.Data;

namespace VebProdavnicaUmetnickihSlika.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json", "application/xml")]
    public class OrderHeaderController : ControllerBase
    {
        private readonly IOrderHeaderRepository orderHeaderRepository;
        private readonly LinkGenerator linkGenerator;
        private readonly IMapper mapper;
        private readonly SieveProcessor sieveProcessor;
        private readonly IOrderDetailRepository orderDetailRepository;
        private readonly ApplicationDBContext _context;

        public OrderHeaderController(IOrderHeaderRepository orderHeaderRepository,
                                     IOrderDetailRepository orderDetailRepository,
                                     LinkGenerator linkGenerator,
                                     IMapper mapper,
                                     SieveProcessor sieveProcessor,
                                     ApplicationDBContext context)
        {
            this.orderHeaderRepository = orderHeaderRepository;
            this.orderDetailRepository = orderDetailRepository;
            this.linkGenerator = linkGenerator;
            this.mapper = mapper;
            this.sieveProcessor = sieveProcessor;
            this._context = context;
        }

        [HttpGet]
        [HttpHead]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        //[Authorize(Roles = "Admin")]
        public ActionResult<List<OrderHeaderDto>> GetOrderHeaders([FromQuery] SieveModel model)
        {
            var orderHeaders = orderHeaderRepository.GetOrderHeaders();
            if (orderHeaders == null)
            {
                return NoContent();
            }
            orderHeaders = sieveProcessor.Apply<OrderHeader>(model, orderHeaders.AsQueryable()).ToList();
            return Ok(mapper.Map<List<OrderHeaderDto>>(orderHeaders));
        }

        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [HttpGet("{orderId}")]
        //[Authorize(Roles = "Admin,Customer")]
        public ActionResult<OrderHeaderDto> GetOrderHeader(Guid orderId)
        {
            var orderHeader = orderHeaderRepository.GetOrderHeaderById(orderId);
            if (orderHeader == null)
            {
                return NotFound("Order not found.");
            }
            return Ok(mapper.Map<OrderHeaderDto>(orderHeader));
        }

        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [HttpGet("customer/{customerId}")]
        //[Authorize(Roles = "Admin,Customer")]
        public ActionResult<OrderHeaderDto> GetOrderHeaderByCustomer(Guid customerId)
        {
            var orderHeaders = orderHeaderRepository.GetOrderHeadersByCustomerId(customerId);
            if (orderHeaders == null)
            {
                return NotFound("Order not found.");
            }
            return Ok(mapper.Map<List<OrderHeaderDto>>(orderHeaders));
        }

        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [HttpGet("search")]
        public IActionResult Search(Guid? adminId, Guid? customerId, DateTime? orderDate, DateTime? shippingDate,
                                    decimal? orderTotal, OrderStatusEnum? orderStatus, PaymentMethodEnum? paymentMethod,
                                    PaymentStatusEnum? paymentStatus, DateTime? paymentDate, String? trackingNumber, String? carrier,
                                    String? phone, String? street, String? city, String? state)
        {
            var orderHeaders = orderHeaderRepository.FindOrderHeaders(adminId, customerId, orderDate, shippingDate, orderTotal,
                                                                      orderStatus, paymentMethod, paymentStatus, paymentDate,
                                                                      trackingNumber, carrier, phone, street, city, state);
            if (orderHeaders == null || !orderHeaders.Any())
            {
                return NotFound("Order not found.");
            }
            return Ok(orderHeaders);
        }

        [HttpGet("status/{status}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public ActionResult<List<OrderVM>> GetOrdersByStatus(OrderStatusEnum status)
        {
            var orderHeaders = orderHeaderRepository.GetOrderHeadersByStatus(status, includeProperties: "Admin,Customer");
            if (orderHeaders == null || !orderHeaders.Any())
            {
                return NoContent();
            }

            var ordersVM = new List<OrderVM>();
            foreach (var orderHeader in orderHeaders)
            {
                var orderDetails = orderDetailRepository.GetOrderDetailsByOrderId(orderHeader.OrderId, includeProperties: "Product");
                var orderVM = new OrderVM()
                {
                    OrderHeader = orderHeader,
                    OrderDetail = orderDetails
                };
                ordersVM.Add(orderVM);
            }
            return Ok(ordersVM);
        }

        [HttpPost]
        [Consumes("application/json")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        //[Authorize(Roles = "Admin,Customer")]
        public ActionResult<OrderHeaderConfirmationDto> CreateOrderHeader([FromBody] OrderHeaderCreationDto orderHeader)
        {
            try
            {
                OrderHeader orderHeaderEntity = mapper.Map<OrderHeader>(orderHeader);
                OrderHeaderConfirmation confirmation = orderHeaderRepository.CreateOrderHeader(orderHeaderEntity);
                orderHeaderRepository.SaveChanges();

                string location = linkGenerator.GetPathByAction("GetOrderHeader", "OrderHeader", new { orderId = confirmation.OrderId });
                return Created(location, mapper.Map<OrderHeaderConfirmationDto>(confirmation));
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "Create error" + ex.ToString());
            }
        }

        [HttpPut]
        [Consumes("application/json")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        //[Authorize(Roles = "Admin,Customer")]
        public ActionResult<OrderHeaderDto> UpdateOrderHeader(OrderHeaderUpdateDto orderHeader)
        {
            try
            {
                var oldOrderHeader = orderHeaderRepository.GetOrderHeaderById(orderHeader.OrderId);
                if (oldOrderHeader == null)
                {
                    return NotFound();
                }
                OrderHeader orderHeaderEntity = mapper.Map<OrderHeader>(orderHeader);
                mapper.Map(orderHeaderEntity, oldOrderHeader);
                orderHeaderRepository.SaveChanges();
                return Ok(mapper.Map<OrderHeaderDto>(oldOrderHeader));
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "Update error");
            }
        }

        [HttpPut("{orderId}/UpdatePaymentIntent")]
        public async Task<IActionResult> UpdatePaymentIntent(Guid orderId, [FromBody] UpdatePaymentIntentRequest request)
        {
            var orderHeader = await _context.OrderHeaders.FirstOrDefaultAsync(o => o.OrderId == orderId);
            if (orderHeader == null)
            {
                return NotFound();
            }
            orderHeader.PaymentIntentId = request.PaymentIntentId;
            _context.OrderHeaders.Update(orderHeader);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        public class UpdatePaymentIntentRequest
        {
            public string PaymentIntentId { get; set; }
        }

        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [HttpDelete("{orderId}")]
        //[Authorize(Roles = "Admin,Customer")]
        public IActionResult DeleteOrderHeader(Guid orderId)
        {
            try
            {
                var orderHeader = orderHeaderRepository.GetOrderHeaderById(orderId);
                if (orderHeader == null)
                {
                    return NotFound();
                }
                orderHeaderRepository.DeleteOrderHeader(orderId);
                orderHeaderRepository.SaveChanges();
                return NoContent();
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "Delete error");
            }
        }

        [HttpPut("update-status/{orderId}")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateOrderStatus(Guid orderId, [FromBody] OrderStatusUpdateDto updateDto)
        {
            try
            {
                var orderHeader = await orderHeaderRepository.GetOrderHeaderByIdAsync(orderId);
                if (orderHeader == null)
                {
                    return NotFound(new { message = "Order not found." });
                }
                orderHeader.OrderStatus = updateDto.Status;
                await orderHeaderRepository.SaveChangesAsync();
                return Ok(new { message = "Order status updated successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = "Error updating order status.", details = ex.Message });
            }
        }

        [HttpOptions]
        [AllowAnonymous]
        public IActionResult GetOrderHeaderOptions()
        {
            Response.Headers.Add("Allow", "GET, POST, PUT, DELETE");
            return Ok();
        }
    }
}
