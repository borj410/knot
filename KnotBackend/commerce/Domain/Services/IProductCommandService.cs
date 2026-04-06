using KnotBackend.commerce.Domain.Model.Aggregates;
using KnotBackend.commerce.Domain.Model.Commands;

namespace KnotBackend.commerce.Domain.Services
{
    public interface IProductCommandService
    {
        Task<Product> Handle(CreateProductCommand command);
        Task<Product?> Handle(UpdateProductStockCommand command);
        Task<Product?> Handle(UpdateProductCommand command);
        Task<bool> Handle(DeleteProductCommand command);
        Task<Product?> Handle(ReactivateProductCommand command);
    }
}
