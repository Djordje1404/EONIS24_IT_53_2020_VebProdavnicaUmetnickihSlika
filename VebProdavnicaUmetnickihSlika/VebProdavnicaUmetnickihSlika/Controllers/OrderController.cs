using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Sieve.Models;
using Sieve.Services;
using VebProdavnicaUmetnickihSlika.Data.Repositories.IRepository;
using VebProdavnicaUmetnickihSlika.Models.Confirmation;
using VebProdavnicaUmetnickihSlika.Models.DTO;
using VebProdavnicaUmetnickihSlika.Models;
using VebProdavnicaUmetnickihSlika.Models.ViewModels;

namespace VebProdavnicaUmetnickihSlika.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly IOrderHeaderRepository orderHeaderRepository;
        private readonly IOrderDetailRepository orderDetailRepository;
        private readonly LinkGenerator linkGenerator;
        private readonly IMapper mapper;
        private readonly SieveProcessor sieveProcessor;
        //private readonly IService service;

        public OrderController(IOrderHeaderRepository orderHeaderRepository, IOrderDetailRepository orderDetailRepository, LinkGenerator linkGenerator, IMapper mapper, SieveProcessor sieveProcessor)
        {
            this.orderHeaderRepository = orderHeaderRepository;
            this.orderDetailRepository = orderDetailRepository;
            this.linkGenerator = linkGenerator;
            this.mapper = mapper;
            this.sieveProcessor = sieveProcessor;
            //service;
        }

        [HttpGet("AllOrders")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        //[Authorize(Roles = "Admin")]
        public ActionResult<List<OrderVM>> GetAllOrders()
        {
            var allOrderHeaders = orderHeaderRepository.GetAll(includeProperties: "Admin,Customer");
            if (allOrderHeaders == null || !allOrderHeaders.Any())
            {
                return NoContent();
            }

            var orderVMs = new List<OrderVM>();
            foreach (var orderHeader in allOrderHeaders)
            {
                var orderDetails = orderDetailRepository.GetAll(u => u.OrderId == orderHeader.OrderId, includeProperties: "Product");

                var orderVM = new OrderVM()
                {
                    OrderHeader = orderHeader,
                    OrderDetail = orderDetails
                };

                orderVMs.Add(orderVM);
            }

            return Ok(orderVMs);
        }

        [HttpGet("{orderId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        //[Authorize(Roles = "Admin")]
        public ActionResult<OrderVM> GetOrderById(Guid orderId)
        {
            var orderHeader = orderHeaderRepository.GetOrderHeaderById(orderId, includeProperties: "Admin,Customer");
            if (orderHeader == null)
            {
                return NotFound();
            }

            var orderDetails = orderDetailRepository.GetOrderDetailsByOrderId(orderId);

            var orderVM = new OrderVM()
            {
                OrderHeader = orderHeader,
                OrderDetail = orderDetails
            };

            return Ok(orderVM);
        }

        [HttpGet("details/{orderId}")]
        [HttpHead]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        //[Authorize(Roles = "Admin")]
        public ActionResult<OrderVM> GetOrderDetailsByOrderId(Guid orderId) //vraća sve detalje za neku prosleđenu porudžbinu (OrderHeaderId)
        {
            var orderHeader = orderHeaderRepository.GetFirstOrDefault(u => u.OrderId == orderId, includeProperties: "Admin,Customer");
            var orderDetails = orderDetailRepository.GetAll(u => u.OrderId == orderId, includeProperties: "Product");

            if (orderHeader == null)
            {
                return NotFound("No order found with that ID.");
            }

            var orderVM = new OrderVM()
            {
                OrderHeader = orderHeader,
                OrderDetail = orderDetails
            };

            return Ok(orderVM);
        }

        [HttpGet("customer/{customerId}")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        //[Authorize(Roles = "Admin,Customer")]
        public ActionResult<List<OrderVM>> GetOrdersByCustomer(Guid customerId)
        {
            // Dobij sve porudžbine za prosleđenog customera
            var orderHeaders = orderHeaderRepository.GetOrderHeadersByCustomerId(customerId, includeProperties: "Admin,Customer");

            if (orderHeaders == null || !orderHeaders.Any())
            {
                return NotFound("No orders found for the customer.");
            }

            var ordersVM = new List<OrderVM>();

            foreach (var orderHeader in orderHeaders)
            {
                // Dobija detalje svake porudžbine
                var orderDetails = orderDetailRepository.GetOrderDetailsByOrderId(orderHeader.OrderId, includeProperties: "Product");

                // Kreira ViewModel za svaku porudžbinu i dodaje je u listu
                var orderVM = new OrderVM()
                {
                    OrderHeader = orderHeader,
                    OrderDetail = orderDetails
                };

                ordersVM.Add(orderVM);
            }

            return Ok(ordersVM);
        }

        //[ProducesResponseType(StatusCodes.Status404NotFound)]
        //[ProducesResponseType(StatusCodes.Status200OK)]
        //[HttpGet("search")]
        //public IActionResult Search(Guid? adminId, Guid? customerId, DateTime? orderDate, DateTime? shippingDate,
        //                                        decimal? orderTotal, OrderStatusEnum? orderStatus, PaymentMethodEnum? paymentMethod,
        //                                        PaymentStatusEnum? paymentStatus, DateTime? paymentDate, String? trackingNumber, String? carrier,
        //                                        String? phone, String? street, String? city, String? state)
        //{
        //    var orderHeaders = orderHeaderRepository.FindOrderHeaders(adminId, customerId, orderDate, shippingDate, orderTotal,
        //                                                              orderStatus, paymentMethod, paymentStatus, paymentDate,
        //                                                              trackingNumber, carrier, phone, street, city, state);
        //    if (orderHeaders == null || !orderHeaders.Any())
        //    {
        //        return NotFound("Order not found.");
        //    }

        //    return Ok(orderHeaders);
        //}

        //[HttpPost]
        //[Consumes("application/json")]
        //[ProducesResponseType(StatusCodes.Status201Created)]
        //[ProducesResponseType(StatusCodes.Status500InternalServerError)]
        //public ActionResult<OrderConfirmationDto> CreateOrder([FromBody] OrderCreationDto orderDto)
        //{
        //    try
        //    {
        //        if (orderDto == null)
        //        {
        //            return BadRequest("Invalid order data.");
        //        }

        //        // Kreiranje novog OrderHeader objekta sa svim potrebnim podacima
        //        OrderHeader orderHeaderEntity = mapper.Map<OrderHeader>(orderDto);
        //        // Generisanje novog orderId
        //        orderHeaderEntity.OrderId = Guid.NewGuid();
        //        OrderHeaderConfirmation headerConfirmation = orderHeaderRepository.CreateOrderHeader(orderHeaderEntity);
        //        orderHeaderRepository.SaveChanges();

        //        // Kreiranje novih OrderDetail objekata sa svim potrebnim podacima
        //        foreach (var detailDto in orderDto.OrderDetails)
        //        {
        //            // Generisanje novog orderDetailId
        //            detailDto.OrderDetailId = Guid.NewGuid();
        //            // Postavite OrderId na Id koji ste dobili prilikom čuvanja OrderHeader-a
        //            detailDto.OrderId = orderHeaderEntity.OrderId;

        //            OrderDetail detailEntity = mapper.Map<OrderDetail>(detailDto);
        //            OrderDetailConfirmation detailConfirmation = orderDetailRepository.CreateOrderDetail(detailEntity);
        //            orderDetailRepository.SaveChanges();
        //        }

        //        // Vratite potvrdu o uspešnom kreiranju porudžbine
        //        string location = linkGenerator.GetPathByAction("GetOrderHeader", "OrderHeader", new { orderId = headerConfirmation.OrderId });
        //        return Created(location, mapper.Map<OrderConfirmationDto>(headerConfirmation));
        //    }
        //    catch (Exception ex)
        //    {
        //        // Ukoliko dođe do greške prilikom čuvanja u bazi podataka, vratite odgovarajući HTTP status kod
        //        return StatusCode(StatusCodes.Status500InternalServerError, "Create error" + ex.ToString());
        //    }
        ////}


        //[HttpPut]
        //[Consumes("application/json")]
        //[ProducesResponseType(StatusCodes.Status404NotFound)]
        //[ProducesResponseType(StatusCodes.Status200OK)]
        //[ProducesResponseType(StatusCodes.Status500InternalServerError)]
        //public ActionResult<OrderHeaderDto> UpdateOrderHeader(OrderHeaderUpdateDto orderHeader)
        //{
        //    try
        //    {
        //        var oldOrderHeader = orderHeaderRepository.GetOrderHeaderById(orderHeader.OrderId);
        //        if (oldOrderHeader == null)
        //        {
        //            return NotFound();
        //        }
        //        OrderHeader orderHeaderEntity = mapper.Map<OrderHeader>(orderHeader);
        //        mapper.Map(orderHeaderEntity, oldOrderHeader);
        //        orderHeaderRepository.SaveChanges();
        //        return Ok(mapper.Map<OrderHeaderDto>(oldOrderHeader));
        //    }

        //    catch (Exception)
        //    {
        //        return StatusCode(StatusCodes.Status500InternalServerError, "Update error");
        //    }
        //}

        //[ProducesResponseType(StatusCodes.Status204NoContent)]
        //[ProducesResponseType(StatusCodes.Status404NotFound)]
        //[ProducesResponseType(StatusCodes.Status500InternalServerError)]
        //[HttpDelete("{orderId}")]
        //public IActionResult DeleteOrderHeader(Guid orderId)
        //{
        //    try
        //    {
        //        var orderHeader = orderHeaderRepository.GetOrderHeaderById(orderId);

        //        if (orderHeader == null)
        //        {
        //            return NotFound();
        //        }

        //        orderHeaderRepository.DeleteOrderHeader(orderId);
        //        orderHeaderRepository.SaveChanges();
        //        return NoContent();
        //    }
        //    catch (Exception)
        //    {
        //        return StatusCode(StatusCodes.Status500InternalServerError, "Delete error");
        //    }
        //}

        //[HttpOptions]
        //[AllowAnonymous]
        //public IActionResult GetOrderHeaderOptions()
        //{
        //    Response.Headers.Add("Allow", "GET, POST, PUT, DELETE");
        //    return Ok();
        //}
    }
}
