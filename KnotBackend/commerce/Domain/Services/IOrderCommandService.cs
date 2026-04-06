using KnotBackend.commerce.Domain.Model.Aggregates;
using KnotBackend.commerce.Domain.Model.Commands;

namespace KnotBackend.commerce.Domain.Services
{
    public interface IOrderCommandService
    {
        Task<Order> Handle(CreateOrderCommand command);
        Task<Order?> Handle(UpdateOrderStatusCommand command);
    }
}
