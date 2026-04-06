using KnotBackend.commerce.Domain.Model.Commands;
using KnotBackend.commerce.Domain.Model.Entities;

namespace KnotBackend.commerce.Domain.Services
{
    public interface ICartItemCommandService
    {
        Task<CartItem> Handle(CreateCartItemCommand command);
        Task<CartItem?> Handle(UpdateCartItemQuantityCommand command);
        Task<bool> Handle(RemoveCartItemCommand command);
    }
}
