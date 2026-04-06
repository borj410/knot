using KnotBackend.commerce.Domain.Repositories;
using KnotBackend.commerce.Interfaces.ACL;
using KnotBackend.shared.Domain.Repositories;

namespace KnotBackend.commerce.Application.ACL
{
    public class ProductContextFacade : IProductContextFacade
    {
        private readonly IProductRepository _productRepository;
        private readonly IUnitOfWork _unitOfWork;

        public ProductContextFacade(IProductRepository productRepository, IUnitOfWork unitOfWork)
        {
            _productRepository = productRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task ForceDeactivateBySellerIdAsync(int sellerId, int anonymizedSellerId)
        {
            var products = await _productRepository.GetAllBySellerIdAsync(sellerId);

            foreach (var product in products)
            {
                product.ForceDeactivate(anonymizedSellerId);
                await _productRepository.UpdateAsync(product);
            }

            await _unitOfWork.CompleteAsync();
        }
    }
}
