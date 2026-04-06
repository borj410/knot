using KnotBackend.commerce.Domain.Model.Entities;
using KnotBackend.commerce.Domain.Model.Queries;

namespace KnotBackend.commerce.Domain.Services
{
    public interface ICartItemQueryService
    {
        Task<CartItem?> Handle(GetCartItemByIdQuery query);
        Task<IEnumerable<CartItem>> Handle(GetAllCartItemsByUserIdQuery query);
    }
}
