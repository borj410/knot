using AutoMapper;
using KnotBackend.commerce.Domain.Model.Commands;
using KnotBackend.commerce.Domain.Model.Queries;
using KnotBackend.commerce.Domain.Services;
using KnotBackend.commerce.Interfaces.REST.Resources;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using KnotBackend.shared.Infrastructure.Authentication;

namespace KnotBackend.commerce.Interfaces.REST.Controllers
{
    [Authorize(Roles = "UserCustomer,Admin")]
    [ApiController]
    [Route("api/v1/cart-items")]
    [Produces("application/json")]
    public class CartItemsController : ControllerBase
    {
        private readonly ICartItemCommandService _cartItemCommandService;
        private readonly ICartItemQueryService _cartItemQueryService;
        private readonly IMapper _mapper;

        public CartItemsController(ICartItemCommandService cartItemCommandService, ICartItemQueryService cartItemQueryService, IMapper mapper)
        {
            _cartItemCommandService = cartItemCommandService;
            _cartItemQueryService = cartItemQueryService;
            _mapper = mapper;
        }

        [HttpPost]
        public async Task<ActionResult<CartItemResource>> CreateCartItem([FromBody] CreateCartItemResource resource)
        {
            try
            {
                var command = new CreateCartItemCommand(resource.ProductId, resource.Quantity, User.GetUserIdFromJwt());
                var cartItem = await _cartItemCommandService.Handle(command);
                return CreatedAtAction(nameof(GetCartItemById), new { id = cartItem.Id }, _mapper.Map<CartItemResource>(cartItem));
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<CartItemResource>> UpdateCartItemQuantity(int id, [FromBody] UpdateCartItemQuantityResource resource)
        {
            var cartItem = await _cartItemCommandService.Handle(new UpdateCartItemQuantityCommand(id, resource.NewQuantity, User.GetUserIdFromJwt()));
            if (cartItem == null) return NotFound();
            return Ok(_mapper.Map<CartItemResource>(cartItem));
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> RemoveCartItem(int id)
        {
            var removed = await _cartItemCommandService.Handle(new RemoveCartItemCommand(id, User.GetUserIdFromJwt()));
            if (!removed) return NotFound();
            return NoContent();
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<CartItemResource>> GetCartItemById(int id)
        {
            var cartItem = await _cartItemQueryService.Handle(new GetCartItemByIdQuery(id));
            if (cartItem == null) return NotFound();
            return Ok(_mapper.Map<CartItemResource>(cartItem));
        }

        [HttpGet("me")]
        public async Task<ActionResult<IEnumerable<CartItemResource>>> GetCartItemsForCurrentUser()
        {
            var cartItems = await _cartItemQueryService.Handle(new GetAllCartItemsByUserIdQuery(User.GetUserIdFromJwt()));
            return Ok(_mapper.Map<IEnumerable<CartItemResource>>(cartItems));
        }
    }
}
