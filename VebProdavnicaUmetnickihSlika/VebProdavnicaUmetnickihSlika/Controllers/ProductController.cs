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
    //[Authorize]
    public class ProductController : ControllerBase
    {
        private readonly IProductRepository productRepository;
        private readonly LinkGenerator linkGenerator;
        private readonly IMapper mapper;
        private readonly SieveProcessor sieveProcessor;
        //private readonly IService service;

        public ProductController(IProductRepository productRepository, LinkGenerator linkGenerator, IMapper mapper, SieveProcessor sieveProcessor)
        {
            this.productRepository = productRepository;
            this.linkGenerator = linkGenerator;
            this.mapper = mapper;
            this.sieveProcessor = sieveProcessor;
            //service;
        }

        [HttpGet]
        [HttpHead]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public ActionResult<List<ProductDto>> GetProducts([FromQuery] SieveModel model)
        {
            var products = productRepository.GetProducts();

            if (products == null)
            {
                return NoContent();
            }
            products = sieveProcessor.Apply<Product>(model, products.AsQueryable()).ToList();
            return Ok(mapper.Map<List<ProductDto>>(products));


        }

        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [HttpGet("{productId}")]
        //[Authorize(Roles = "Admin")]
        public ActionResult<ProductDto> GetProduct(Guid productId)
        {
            var product = productRepository.GetProductById(productId);

            if (product == null)
            {
                return NotFound("Product not found.");
            }
            return Ok(mapper.Map<ProductDto>(product));
        }

        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [HttpGet("search")]
        [Authorize(Roles = "Admin")]
        public IActionResult Search(String? name, String? code, String? technique, int? stock, Guid? artPeriodId, Guid? coverTypeId, Guid? artistId)
        {
            var products = productRepository.FindProducts(name, code, technique, stock, artPeriodId, coverTypeId, artistId);
            if (products == null || !products.Any())
            {
                return NotFound("Product not found.");
            }

            return Ok(products);
        }

        [HttpPost]
        [Consumes("application/json")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [Authorize(Roles = "Admin")]
        public ActionResult<ProductConfirmationDto> CreateProduct([FromBody] ProductCreationDto product)
        {
            try
            {
                Product productEntity = mapper.Map<Product>(product);
                ProductConfirmation confirmation = productRepository.CreateProduct(productEntity);
                productRepository.SaveChanges();

                string location = linkGenerator.GetPathByAction("GetProduct", "Product", new { productId = confirmation.ProductId });

                return Created(location, mapper.Map<ProductConfirmationDto>(confirmation));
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
        [Authorize(Roles = "Admin")]
        public ActionResult<ProductDto> UpdateProduct(ProductUpdateDto product)
        {
            try
            {
                var oldProduct = productRepository.GetProductById(product.ProductId);
                if (oldProduct == null)
                {
                    return NotFound();
                }
                Product productEntity = mapper.Map<Product>(product);
                mapper.Map(productEntity, oldProduct);
                productRepository.SaveChanges();
                return Ok(mapper.Map<ProductDto>(oldProduct));
            }

            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "Update error");
            }
        }

        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [HttpDelete("{productId}")]
        [Authorize(Roles = "Admin")]
        public IActionResult DeleteProduct(Guid productId)
        {
            try
            {
                var product = productRepository.GetProductById(productId);

                if (product == null)
                {
                    return NotFound();
                }

                productRepository.DeleteProduct(productId);
                productRepository.SaveChanges();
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
