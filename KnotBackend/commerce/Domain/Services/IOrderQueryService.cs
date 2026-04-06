using KnotBackend.commerce.Domain.Model.Aggregates;
using KnotBackend.commerce.Domain.Model.Queries;

namespace KnotBackend.commerce.Domain.Services
{
    public interface IOrderQueryService
    {
        Task<Order?> Handle(GetOrderByIdQuery query);
        Task<Order?> Handle(GetOrderByCodeQuery query);
        Task<IEnumerable<Order>> Handle(GetOrdersByUserIdQuery query);
        Task<IEnumerable<Order>> Handle(GetAllOrdersQuery query);
    }
}
