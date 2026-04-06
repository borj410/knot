using AutoMapper;
using KnotBackend.commerce.Domain.Model.Commands;
using KnotBackend.commerce.Domain.Model.Queries;
using KnotBackend.commerce.Domain.Services;
using KnotBackend.commerce.Interfaces.REST.Resources;
using KnotBackend.commerce.Domain.Model.ValueObjects;
using KnotBackend.users.Interfaces.ACL;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using KnotBackend.shared.Infrastructure.Authentication;
using Swashbuckle.AspNetCore.Annotations;

namespace KnotBackend.commerce.Interfaces.REST.Controllers
{
    [ApiController]
    [Route("api/v1/products")]
    [Produces("application/json")]
    public class ProductsController : ControllerBase
    {
        private readonly IProductQueryService _productQueryService;
        private readonly IProductCommandService _productCommandService;
        private readonly IUserCustomerContextFacade _userCustomerContextFacade;
        private readonly IUserAdminContextFacade _userAdminContextFacade;
        private readonly IMapper _mapper;

        public ProductsController(
            IProductQueryService productQueryService,
            IProductCommandService productCommandService,
            IUserCustomerContextFacade userCustomerContextFacade,
            IUserAdminContextFacade userAdminContextFacade,
            IMapper mapper)
        {
            _productQueryService = productQueryService;
            _productCommandService = productCommandService;
            _userCustomerContextFacade = userCustomerContextFacade;
            _userAdminContextFacade = userAdminContextFacade;
            _mapper = mapper;
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductResource>>> GetAllProducts()
        {
            var products = await _productQueryService.Handle(new GetAllProductsQuery());
            return Ok(_mapper.Map<IEnumerable<ProductResource>>(products));
        }

        [AllowAnonymous]
        [HttpGet("{id:int}")]
        public async Task<ActionResult<ProductResource>> GetProductById(int id)
        {
            var product = await _productQueryService.Handle(new GetProductByIdQuery(id));
            if (product == null) return NotFound();
            return Ok(_mapper.Map<ProductResource>(product));
        }

        [AllowAnonymous]
        [HttpGet("seller/{sellerId:int}")]
        public async Task<ActionResult<IEnumerable<ProductResource>>> GetProductsBySellerId(int sellerId)
        {
            var products = await _productQueryService.Handle(new GetProductsBySellerIdQuery(sellerId));
            return Ok(_mapper.Map<IEnumerable<ProductResource>>(products));
        }

        /// <summary>
        /// Returns products filtered by category.
        /// </summary>
        [AllowAnonymous]
        [HttpGet("category/{category}")]
        [SwaggerOperation(
            Summary = "Get products by category.",
            Description = "Returns active products for the specified category, including SellerId."
        )]
        [ProducesResponseType(typeof(IEnumerable<ProductResource>), 200)]
        public async Task<ActionResult<IEnumerable<ProductResource>>> GetProductsByCategory(Category category)
        {
            var products = await _productQueryService.Handle(new GetProductsByCategoryQuery(category));
            return Ok(_mapper.Map<IEnumerable<ProductResource>>(products));
        }

        /// <summary>
        /// Checks whether a product was published by an admin account.
        /// </summary>
        [AllowAnonymous]
        [HttpGet("{id:int}/published-by-admin")]
        [SwaggerOperation(
            Summary = "Check if product publisher is admin.",
            Description = "Returns true when the seller linked to the product is an admin user."
        )]
        [ProducesResponseType(typeof(object), 200)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<object>> IsPublishedByAdmin(int id)
        {
            var product = await _productQueryService.Handle(new GetProductByIdQuery(id));
            if (product == null)
            {
                return NotFound();
            }

            var isAdminPublisher = await _userAdminContextFacade.ExistsUserAdminById(product.SellerId);
            return Ok(new { isAdminPublisher });
        }

        [Authorize(Roles = "UserCustomer,Admin")]
        [HttpPost]
        public async Task<ActionResult<ProductResource>> CreateProduct([FromBody] CreateProductResource resource)
        {
            try
            {
                var requesterId = GetUserIdFromToken();
                var isAdmin = User.IsInRole("Admin");
                var canPublish = isAdmin || await _userCustomerContextFacade.HasSellerPlanAsync(requesterId);

                if (!canPublish)
                {
                    return StatusCode(StatusCodes.Status403Forbidden, new
                    {
                        message = "Only seller users or admins can publish products."
                    });
                }

                var command = new CreateProductCommand(
                    resource.Name,
                    resource.Description,
                    requesterId,
                    resource.CostPrice,
                    resource.SalePrice,
                    resource.Stock,
                    resource.Category,
                    resource.Image);
                var product = await _productCommandService.Handle(command);
                var productResource = _mapper.Map<ProductResource>(product);
                return CreatedAtAction(nameof(GetProductById), new { id = product.Id }, productResource);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [Authorize(Roles = "UserCustomer,Admin")]
        [HttpPut("{id:int}/stock")]
        public async Task<ActionResult<ProductResource>> AddProductStock(int id, [FromBody] UpdateProductStockResource resource)
        {
            try
            {
                var requesterId = GetUserIdFromToken();
                if (!await CanEditProduct(id, requesterId))
                {
                    return StatusCode(StatusCodes.Status403Forbidden, new { message = "Not allowed to manage this product." });
                }

                var product = await _productCommandService.Handle(new UpdateProductStockCommand(id, resource.QuantityToAdd));
                if (product == null) return NotFound();
                return Ok(_mapper.Map<ProductResource>(product));
            }
            catch (Exception ex) when (ex is ArgumentException || ex is InvalidOperationException)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [Authorize(Roles = "UserCustomer,Admin")]
        [HttpPut("{id:int}")]
        public async Task<ActionResult<ProductResource>> UpdateProduct(int id, [FromBody] UpdateProductResource resource)
        {
            try
            {
                var requesterId = GetUserIdFromToken();
                if (!await CanEditProduct(id, requesterId))
                {
                    return StatusCode(StatusCodes.Status403Forbidden, new { message = "Not allowed to manage this product." });
                }

                var product = await _productCommandService.Handle(new UpdateProductCommand(id, resource.Name, resource.Description, resource.SalePrice, resource.Image));
                if (product == null) return NotFound();
                return Ok(_mapper.Map<ProductResource>(product));
            }
            catch (Exception ex) when (ex is ArgumentException || ex is InvalidOperationException)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [Authorize(Roles = "UserCustomer,Admin")]
        [HttpPatch("{id:int}/deactivate")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var requesterId = GetUserIdFromToken();
            if (!await CanDeleteProduct(id, requesterId))
            {
                return StatusCode(StatusCodes.Status403Forbidden, new { message = "Not allowed to manage this product." });
            }

            var deleted = await _productCommandService.Handle(new DeleteProductCommand(id));
            if (!deleted) return NotFound();
            return NoContent();
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("deactivated")]
        [SwaggerOperation(Summary = "Get deactivated products")]
        public async Task<ActionResult<IEnumerable<ProductResource>>> GetDeletedProducts()
        {
            var products = await _productQueryService.Handle(new GetDeletedProductsQuery());
            return Ok(_mapper.Map<IEnumerable<ProductResource>>(products));
        }

        [Authorize(Roles = "Admin")]
        [HttpPatch("{id:int}/reactivate")]
        public async Task<ActionResult<ProductResource>> ReactivateProduct(int id)
        {
            var product = await _productCommandService.Handle(new ReactivateProductCommand(id));
            if (product == null) return NotFound();
            return Ok(_mapper.Map<ProductResource>(product));
        }

        private int GetUserIdFromToken()
        {
            return User.GetUserIdFromJwt();
        }

        private async Task<bool> CanEditProduct(int productId, int requesterId)
        {
            var product = await _productQueryService.Handle(new GetProductByIdQuery(productId));
            if (product == null)
            {
                return false;
            }

            var hasSellerPlan = await _userCustomerContextFacade.HasSellerPlanAsync(requesterId);
            return hasSellerPlan && product.SellerId == requesterId;
        }

        private async Task<bool> CanDeleteProduct(int productId, int requesterId)
        {
            if (User.IsInRole("Admin"))
            {
                return true;
            }

            var product = await _productQueryService.Handle(new GetProductByIdQuery(productId));
            if (product == null)
            {
                return false;
            }

            var hasSellerPlan = await _userCustomerContextFacade.HasSellerPlanAsync(requesterId);
            return hasSellerPlan && product.SellerId == requesterId;
        }
    }
}
