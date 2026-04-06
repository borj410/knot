using AutoMapper;
using KnotBackend.commerce.Domain.Model.Commands;
using KnotBackend.commerce.Domain.Model.Queries;
using KnotBackend.commerce.Domain.Model.ValueObjects;
using KnotBackend.commerce.Domain.Services;
using KnotBackend.commerce.Interfaces.REST.Resources;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using KnotBackend.shared.Infrastructure.Authentication;

namespace KnotBackend.commerce.Interfaces.REST.Controllers
{
    [Authorize(Roles = "UserCustomer,Admin")]
    [ApiController]
    [Route("api/v1/orders")]
    [Produces("application/json")]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderCommandService _orderCommandService;
        private readonly IOrderQueryService _orderQueryService;
        private readonly IMapper _mapper;

        public OrdersController(IOrderCommandService orderCommandService, IOrderQueryService orderQueryService, IMapper mapper)
        {
            _orderCommandService = orderCommandService;
            _orderQueryService = orderQueryService;
            _mapper = mapper;
        }

        [HttpPost]
        public async Task<ActionResult<OrderResource>> CreateOrder([FromBody] CreateOrderResource resource)
        {
            try
            {
                var command = new CreateOrderCommand(
                    User.GetUserIdFromJwt(),
                    resource.UserEmail,
                    resource.UserPhone,
                    resource.UserFullName,
                    resource.RecipientName,
                    resource.Status,
                    resource.IsDelivery,
                    resource.ShippingDetails == null
                        ? null
                        : new Shipping(
                            resource.ShippingDetails.Address,
                            resource.ShippingDetails.City,
                            resource.ShippingDetails.District,
                            resource.ShippingDetails.Reference));
                var order = await _orderCommandService.Handle(command);
                return CreatedAtAction(nameof(GetOrderById), new { id = order.Id }, _mapper.Map<OrderResource>(order));
            }
            catch (Exception ex) when (ex is ArgumentException || ex is InvalidOperationException)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<OrderResource>> GetOrderById(int id)
        {
            var order = await _orderQueryService.Handle(new GetOrderByIdQuery(id));
            if (order == null) return NotFound();
            return Ok(_mapper.Map<OrderResource>(order));
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<OrderResource>>> GetAllOrders()
        {
            var orders = await _orderQueryService.Handle(new GetAllOrdersQuery());
            return Ok(_mapper.Map<IEnumerable<OrderResource>>(orders));
        }

        [HttpGet("code/{code}")]
        public async Task<ActionResult<OrderResource>> GetOrderByCode(string code)
        {
            var order = await _orderQueryService.Handle(new GetOrderByCodeQuery(code));
            if (order == null) return NotFound();
            return Ok(_mapper.Map<OrderResource>(order));
        }

        [HttpGet("me")]
        public async Task<ActionResult<IEnumerable<OrderResource>>> GetOrdersForCurrentUser()
        {
            var orders = await _orderQueryService.Handle(new GetOrdersByUserIdQuery(User.GetUserIdFromJwt()));
            return Ok(_mapper.Map<IEnumerable<OrderResource>>(orders));
        }

        [HttpPut("{orderId:int}/status")]
        public async Task<ActionResult<OrderResource>> UpdateOrderStatus(int orderId, [FromBody] UpdateOrderStatusResource resource)
        {
            try
            {
                var order = await _orderCommandService.Handle(new UpdateOrderStatusCommand(orderId, resource.Status));
                if (order == null) return NotFound();
                return Ok(_mapper.Map<OrderResource>(order));
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
