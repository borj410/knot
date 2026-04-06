using KnotBackend.commerce.Domain.Model.Aggregates;
using KnotBackend.commerce.Domain.Model.Queries;
using KnotBackend.commerce.Domain.Repositories;
using KnotBackend.commerce.Domain.Services;

namespace KnotBackend.commerce.Application.Internal.QueryServices
{
    public class ProductQueryService : IProductQueryService
    {
        private readonly IProductRepository _productRepository;

        public ProductQueryService(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<Product?> Handle(GetProductByIdQuery query)
        {
            return await _productRepository.GetByIdAsync(query.ProductId);
        }

        public async Task<IEnumerable<Product>> Handle(GetAllProductsQuery query)
        {
            return await _productRepository.GetAllAsync();
        }

        public async Task<IEnumerable<Product>> Handle(GetProductsByCategoryQuery query)
        {
            return await _productRepository.GetByCategoryAsync(query.Category);
        }

        public async Task<IEnumerable<Product>> Handle(GetProductsBySellerIdQuery query)
        {
            return await _productRepository.GetBySellerIdAsync(query.SellerId);
        }

        public async Task<IEnumerable<Product>> Handle(GetDeletedProductsQuery query)
        {
            return await _productRepository.GetAllDeletedAsync();
        }
    }
}
