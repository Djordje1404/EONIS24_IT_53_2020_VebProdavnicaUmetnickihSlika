using AutoMapper;
using IT_53_2020_VebProdavnicaUmetnickihSlika.Data.Repositories.IRepository;
using IT_53_2020_VebProdavnicaUmetnickihSlika.Models;
using IT_53_2020_VebProdavnicaUmetnickihSlika.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace IT_53_2020_VebProdavnicaUmetnickihSlika.Controllers
{
    [Route("api/products")]
    [ApiController]
    [Produces("application/json", "application/xml")]
    [Authorize(Roles = SD.Role_Admin)]
    public class ProductController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly LinkGenerator _linkGenerator;
        private readonly IMapper mapper;

        public ProductController(IUnitOfWork unitOfWork, LinkGenerator linkGenerator, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _linkGenerator = linkGenerator;
            this.mapper = mapper;
        }

        [HttpGet]
        [HttpHead]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public ActionResult<List<Product>> GetProducts()
        {
            var products = _unitOfWork.Product.GetAll();
            if (products == null)
            {
                return NoContent();
            }
            return Ok(products);
        }

        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [HttpGet("{ProductId}")]
        public ActionResult<Product> GetProduct(Guid Id)
        {
            var product = _unitOfWork.Product.GetById(Id);
            if (product == null)
            {
                return NoContent();
            }

            return Ok(product);
        }

        [HttpPost]
        [Consumes("application/json")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public ActionResult<Product> CreateProduct([FromBody] Product product)
        {
            try
            {
                _unitOfWork.Product.Create(product);
                _unitOfWork.Save();

                string location = _linkGenerator.GetPathByAction("GetProduct", "Product", new { Id = product.ProductId });

                return Created(location, product);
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
        public ActionResult<Product> UpdateProduct(Product product)
        {
            try
            {
                var oldProduct = _unitOfWork.Product.GetById(product.ProductId);
                if (oldProduct == null)
                {
                    return NotFound();
                }
                Product productEntity = mapper.Map<Product>(product);
                mapper.Map(productEntity, oldProduct);
                _unitOfWork.Save();
                return Ok(oldProduct);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "Update error");
            }
        }

        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [HttpDelete("{ProductId}")]
        public IActionResult DeleteProduct(int? id)//string, int, guid??
        {
            try
            {
                if (id == null)
                {
                    return BadRequest("Product ID cannot be null.");
                }

                var product = _unitOfWork.Product.GetFirstOrDefault(u => u.ProductId == id);
                if (product == null)
                {
                    return NotFound();
                }

                _unitOfWork.Product.Delete(product);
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
        public IActionResult GetProductOptions()
        {
            Response.Headers.Add("Allow", "GET, POST, PUT, DELETE");
            return Ok();
        }
    }
}
