using KnotBackend.commerce.Domain.Model.Entities;
using KnotBackend.commerce.Domain.Model.Queries;
using KnotBackend.commerce.Domain.Repositories;
using KnotBackend.commerce.Domain.Services;

namespace KnotBackend.commerce.Application.Internal.QueryServices
{
    public class CartItemQueryService : ICartItemQueryService
    {
        private readonly ICartItemRepository _cartItemRepository;

        public CartItemQueryService(ICartItemRepository cartItemRepository)
        {
            _cartItemRepository = cartItemRepository;
        }

        public async Task<CartItem?> Handle(GetCartItemByIdQuery query)
        {
            return await _cartItemRepository.GetByIdAsync(query.CartItemId);
        }

        public async Task<IEnumerable<CartItem>> Handle(GetAllCartItemsByUserIdQuery query)
        {
            return await _cartItemRepository.GetCartItemsByUserIdAsync(query.UserCustomerId);
        }
    }
}
