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

namespace VebProdavnicaUmetnickihSlika.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json", "application/xml")]
    [Authorize(Roles = "Admin, Customer")]
    public class OrderDetailController : ControllerBase
    {
        private readonly IOrderDetailRepository orderDetailRepository;
        private readonly LinkGenerator linkGenerator;
        private readonly IMapper mapper;
        private readonly SieveProcessor sieveProcessor;
        //private readonly IService service;

        public OrderDetailController(IOrderDetailRepository orderDetailRepository, LinkGenerator linkGenerator, IMapper mapper, SieveProcessor sieveProcessor)
        {
            this.orderDetailRepository = orderDetailRepository;
            this.linkGenerator = linkGenerator;
            this.mapper = mapper;
            this.sieveProcessor = sieveProcessor;
            //service;
        }

        [HttpGet]
        [HttpHead]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [Authorize(Roles = "Admin")]
        public ActionResult<List<OrderDetailDto>> GetOrderDetails([FromQuery] SieveModel model)
        {
            var orderDetails = orderDetailRepository.GetOrderDetails(null);

            if (orderDetails == null)
            {
                return NoContent();
            }
            orderDetails = sieveProcessor.Apply<OrderDetail>(model, orderDetails.AsQueryable()).ToList();
            return Ok(mapper.Map<List<OrderDetailDto>>(orderDetails));


        }

        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [HttpGet("{orderDetailId}")]
        [Authorize(Roles = "Admin,Customer")]
        public ActionResult<OrderDetailDto> GetOrderDetail(Guid orderDetailId)
        {
            var orderDetail = orderDetailRepository.GetOrderDetailById(orderDetailId);

            if (orderDetail == null)
            {
                return NotFound("Order detail not found.");
            }
            return Ok(mapper.Map<OrderDetailDto>(orderDetail));
        }

        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [HttpGet("search")]
        public IActionResult Search(Guid? orderId, Guid? productId, int? quantity)
        {
            var orderDetails = orderDetailRepository.FindOrderDetails(orderId, productId, quantity);
            if (orderDetails == null || !orderDetails.Any())
            {
                return NotFound("Order detail not found.");
            }

            return Ok(orderDetails);
        }

        [HttpPost]
        [Consumes("application/json")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [Authorize(Roles = "Admin,Customer")]
        public ActionResult<OrderDetailConfirmationDto> CreateOrderDetail([FromBody] OrderDetailCreationDto orderDetail)
        {
            try
            {
                OrderDetail orderDetailEntity = mapper.Map<OrderDetail>(orderDetail);
                OrderDetailConfirmation confirmation = orderDetailRepository.CreateOrderDetail(orderDetailEntity);
                orderDetailRepository.SaveChanges();

                string location = linkGenerator.GetPathByAction("GetOrderDetail", "OrderDetail", new { orderDetailId = confirmation.OrderDetailId });

                return Created(location, mapper.Map<OrderDetailConfirmationDto>(confirmation));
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
        [Authorize(Roles = "Admin,Customer")]
        public ActionResult<OrderDetailDto> UpdateOrderDetail(OrderDetailUpdateDto orderDetail)
        {
            try
            {
                var oldOrderDetail = orderDetailRepository.GetOrderDetailById(orderDetail.OrderDetailId);
                if (oldOrderDetail == null)
                {
                    return NotFound();
                }
                OrderDetail orderDetailEntity = mapper.Map<OrderDetail>(orderDetail);
                mapper.Map(orderDetailEntity, oldOrderDetail);
                orderDetailRepository.SaveChanges();
                return Ok(mapper.Map<OrderDetailDto>(oldOrderDetail));
            }

            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "Update error");
            }
        }

        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [HttpDelete("{orderDetailId}")]
        [Authorize(Roles = "Admin,Customer")]
        public IActionResult DeleteOrderDetail(Guid orderDetailId)
        {
            try
            {
                var orderDetail = orderDetailRepository.GetOrderDetailById(orderDetailId);

                if (orderDetail == null)
                {
                    return NotFound();
                }

                orderDetailRepository.DeleteOrderDetail(orderDetailId);
                orderDetailRepository.SaveChanges();
                return NoContent();
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "Delete error");
            }
        }

        [HttpOptions]
        [AllowAnonymous]
        public IActionResult GetOrderDetailOptions()
        {
            Response.Headers.Add("Allow", "GET, POST, PUT, DELETE");
            return Ok();
        }



    }
}
