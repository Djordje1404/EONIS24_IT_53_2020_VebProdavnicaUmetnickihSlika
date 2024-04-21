using AutoMapper;
using IT_53_2020_VebProdavnicaUmetnickihSlika.Data.Repositories.IRepository;
using IT_53_2020_VebProdavnicaUmetnickihSlika.Models;
using IT_53_2020_VebProdavnicaUmetnickihSlika.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace IT_53_2020_VebProdavnicaUmetnickihSlika.Controllers
{
    [Route("api/orderheaders")]
    [ApiController]
    [Produces("application/json", "application/xml")]
    [Authorize]
    public class OrderHeaderController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly LinkGenerator _linkGenerator;
        private readonly IMapper mapper;

        public OrderHeaderController(IUnitOfWork unitOfWork, LinkGenerator linkGenerator, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _linkGenerator = linkGenerator;
            this.mapper = mapper;
        }

        [HttpGet]
        [HttpHead]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public ActionResult<List<OrderHeader>> GetOrderHeaders()
        {
            var orderHeaders = _unitOfWork.OrderHeader.GetAll();
            if (orderHeaders == null)
            {
                return NoContent();
            }
            return Ok(orderHeaders);
        }

        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [HttpGet("{OrderHeaderId}")]
        public ActionResult<OrderHeader> GetOrderHeader(int? Id) //int? -> Guid
        {
            //var orderHeader = _unitOfWork.OrderHeader.GetById(Id);
            var orderHeader = _unitOfWork.OrderHeader.GetFirstOrDefault(u => u.OrderId == Id, includeProperties: "OrderDetails, Employee"); // Ukljucuje OrderDetails i Employee
            if (orderHeader == null)
            {
                return NoContent();
            }

            return Ok(orderHeader);
        }

        [HttpPost]
        [Consumes("application/json")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public ActionResult<OrderHeader> CreateOrderHeader([FromBody] OrderHeader orderHeader)
        {
            try
            {
                _unitOfWork.OrderHeader.Create(orderHeader);
                _unitOfWork.Save();

                string location = _linkGenerator.GetPathByAction("GetOrderHeader", "OrderHeader", new { Id = orderHeader.OrderId });

                return Created(location, orderHeader);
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
        public ActionResult<OrderHeader> UpdateOrderHeader(OrderHeader orderHeader)
        {
            try
            {
                var oldOrderHeader = _unitOfWork.OrderHeader.GetById(orderHeader.OrderId);
                if (oldOrderHeader == null)
                {
                    return NotFound();
                }
                OrderHeader orderHeaderEntity = mapper.Map<OrderHeader>(orderHeader);
                mapper.Map(orderHeaderEntity, oldOrderHeader);
                _unitOfWork.Save();
                return Ok(oldOrderHeader);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "Update error");
            }
        }

        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [HttpDelete("{OrderHeaderId}")]
        public IActionResult DeleteOrderHeader(int? id)//string, int, guid??
        {
            try
            {
                if (id == null)
                {
                    return BadRequest("OrderHeader ID cannot be null.");
                }

                var orderHeader = _unitOfWork.OrderHeader.GetFirstOrDefault(u => u.OrderId == id);
                if (orderHeader == null)
                {
                    return NotFound();
                }

                _unitOfWork.OrderHeader.Delete(orderHeader);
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
        public IActionResult GetOrderHeaderOptions()
        {
            Response.Headers.Add("Allow", "GET, POST, PUT, DELETE");
            return Ok();
        }
    }
}
