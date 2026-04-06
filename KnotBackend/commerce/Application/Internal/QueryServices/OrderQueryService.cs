using KnotBackend.commerce.Domain.Model.Aggregates;
using KnotBackend.commerce.Domain.Model.Queries;
using KnotBackend.commerce.Domain.Repositories;
using KnotBackend.commerce.Domain.Services;

namespace KnotBackend.commerce.Application.Internal.QueryServices
{
    public class OrderQueryService : IOrderQueryService
    {
        private readonly IOrderRepository _orderRepository;

        public OrderQueryService(IOrderRepository orderRepository)
        {
            _orderRepository = orderRepository;
        }

        public async Task<Order?> Handle(GetOrderByIdQuery query)
        {
            return await _orderRepository.GetByIdAsync(query.OrderId);
        }

        public async Task<Order?> Handle(GetOrderByCodeQuery query)
        {
            return await _orderRepository.GetOrderByCodeAsync(query.OrderCode);
        }

        public async Task<IEnumerable<Order>> Handle(GetOrdersByUserIdQuery query)
        {
            return await _orderRepository.GetOrdersByUserIdAsync(query.UserCustomerId);
        }

        public async Task<IEnumerable<Order>> Handle(GetAllOrdersQuery query)
        {
            return await _orderRepository.FindAllAsync();
        }
    }
}
