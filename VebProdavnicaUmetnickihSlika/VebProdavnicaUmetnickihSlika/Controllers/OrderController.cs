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

        
    }
}
