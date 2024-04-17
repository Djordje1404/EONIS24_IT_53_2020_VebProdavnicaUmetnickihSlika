using AutoMapper;
using IT_53_2020_VebProdavnicaUmetnickihSlika.Data.Repositories.IRepository;
using IT_53_2020_VebProdavnicaUmetnickihSlika.Models;
using IT_53_2020_VebProdavnicaUmetnickihSlika.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace IT_53_2020_VebProdavnicaUmetnickihSlika.Controllers
{
    [Route("api/orderdetails")]
    [ApiController]
    [Produces("application/json", "application/xml")]
    [Authorize(Roles = SD.Role_Admin)]
    public class OrderDetailController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly LinkGenerator _linkGenerator;
        private readonly IMapper mapper;

        public OrderDetailController(IUnitOfWork unitOfWork, LinkGenerator linkGenerator, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _linkGenerator = linkGenerator;
            this.mapper = mapper;
        }

        [HttpGet]
        [HttpHead]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public ActionResult<List<OrderDetail>> GetOrderDetails()
        {
            var orderDetails = _unitOfWork.OrderDetail.GetAll();
            if (orderDetails == null)
            {
                return NoContent();
            }
            return Ok(orderDetails);
        }

        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [HttpGet("{OrderDetailId}")]
        public ActionResult<OrderDetail> GetOrderDetail(Guid Id)
        {
            var orderDetail = _unitOfWork.OrderDetail.GetById(Id);
            if (orderDetail == null)
            {
                return NoContent();
            }

            return Ok(orderDetail);
        }

        [HttpPost]
        [Consumes("application/json")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public ActionResult<OrderDetail> CreateOrderDetail([FromBody] OrderDetail orderDetail)
        {
            try
            {
                _unitOfWork.OrderDetail.Create(orderDetail);
                _unitOfWork.Save();

                string location = _linkGenerator.GetPathByAction("GetOrderDetail", "OrderDetail", new { Id = orderDetail.OrderDetailId });

                return Created(location, orderDetail);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "Create error");
            }
        }

        [HttpPut]
        [Consumes("application/json")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public ActionResult<OrderDetail> UpdateOrderDetail(OrderDetail orderDetail)
        {
            try
            {
                var oldOrderDetail = _unitOfWork.OrderDetail.GetById(orderDetail.OrderDetailId);
                if (oldOrderDetail == null)
                {
                    return NotFound();
                }
                OrderDetail orderDetailEntity = mapper.Map<OrderDetail>(orderDetail);
                mapper.Map(orderDetailEntity, oldOrderDetail);
                _unitOfWork.Save();
                return Ok(oldOrderDetail);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "Update error");
            }
        }

        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [HttpDelete("{OrderDetailId}")]
        public IActionResult DeleteOrderDetail(int? id)//string, int, guid??
        {
            try
            {
                if (id == null)
                {
                    return BadRequest("OrderDetail ID cannot be null.");
                }

                var orderDetail = _unitOfWork.OrderDetail.GetFirstOrDefault(u => u.OrderDetailId == id);
                if (orderDetail == null)
                {
                    return NotFound();
                }

                _unitOfWork.OrderDetail.Delete(orderDetail);
                _unitOfWork.Save();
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
