using KnotBackend.commerce.Domain.Model.Aggregates;
using KnotBackend.commerce.Domain.Model.Queries;

namespace KnotBackend.commerce.Domain.Services
{
    public interface IProductQueryService
    {
        Task<Product?> Handle(GetProductByIdQuery query);
        Task<IEnumerable<Product>> Handle(GetAllProductsQuery query);
        Task<IEnumerable<Product>> Handle(GetProductsByCategoryQuery query);
        Task<IEnumerable<Product>> Handle(GetProductsBySellerIdQuery query);
        Task<IEnumerable<Product>> Handle(GetDeletedProductsQuery query);
    }
}
