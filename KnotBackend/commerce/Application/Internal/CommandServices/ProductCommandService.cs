using KnotBackend.commerce.Domain.Model.Aggregates;
using KnotBackend.commerce.Domain.Model.Commands;
using KnotBackend.commerce.Domain.Repositories;
using KnotBackend.commerce.Domain.Services;
using KnotBackend.shared.Domain.Repositories;
using KnotBackend.users.Interfaces.ACL;

namespace KnotBackend.commerce.Application.Internal.CommandServices
{
    public class ProductCommandService : IProductCommandService
    {
        private readonly IProductRepository _productRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserCustomerContextFacade _userCustomerContextFacade;
        private readonly IUserAdminContextFacade _userAdminContextFacade;

        public ProductCommandService(
            IProductRepository productRepository,
            IUnitOfWork unitOfWork,
            IUserCustomerContextFacade userCustomerContextFacade,
            IUserAdminContextFacade userAdminContextFacade)
        {
            _productRepository = productRepository;
            _unitOfWork = unitOfWork;
            _userCustomerContextFacade = userCustomerContextFacade;
            _userAdminContextFacade = userAdminContextFacade;
        }

        public async Task<Product> Handle(CreateProductCommand command)
        {
            var existsAsAdmin = await _userAdminContextFacade.ExistsUserAdminById(command.SellerId);
            var hasSellerPlan = existsAsAdmin || await _userCustomerContextFacade.HasSellerPlanAsync(command.SellerId);
            if (!hasSellerPlan)
            {
                throw new ArgumentException("Only seller users or admins can publish products.");
            }

            if (await _productRepository.ExistsByNameAndSellerAsync(command.Name, command.SellerId))
            {
                throw new ArgumentException("A product with the same name already exists for this seller.");
            }

            var product = new Product(
                command.Name,
                command.Description,
                command.SellerId,
                command.CostPrice,
                command.SalePrice,
                command.Stock,
                command.Category,
                command.Image);

            await _productRepository.AddAsync(product);
            await _unitOfWork.CompleteAsync();
            return product;
        }

        public async Task<Product?> Handle(UpdateProductStockCommand command)
        {
            var product = await _productRepository.GetByIdAsync(command.ProductId);
            if (product == null) return null;

            if (!product.IsActive)
            {
                throw new InvalidOperationException("Cannot add stock to an inactive product.");
            }

            if (command.QuantityToAdd <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(command.QuantityToAdd), "Quantity to add must be positive.");
            }

            product.AddStock(command.QuantityToAdd);
            await _productRepository.UpdateAsync(product);
            await _unitOfWork.CompleteAsync();
            return product;
        }

        public async Task<Product?> Handle(UpdateProductCommand command)
        {
            var product = await _productRepository.GetByIdAsync(command.Id);
            if (product == null) return null;

            if (!product.IsActive)
            {
                throw new InvalidOperationException("Cannot update an inactive product.");
            }

            product.UpdateName(command.Name);
            product.UpdateDescription(command.Description);
            product.UpdateSalePrice(command.SalePrice);
            product.UpdateImage(command.Image);

            await _productRepository.UpdateAsync(product);
            await _unitOfWork.CompleteAsync();
            return product;
        }

        public async Task<bool> Handle(DeleteProductCommand command)
        {
            var product = await _productRepository.GetByIdAsync(command.Id);
            if (product == null) return false;

            product.Deactivate();
            await _productRepository.DeleteAsync(product);
            await _unitOfWork.CompleteAsync();
            return true;
        }

        public async Task<Product?> Handle(ReactivateProductCommand command)
        {
            var product = await _productRepository.GetByIdAsync(command.ProductId);
            if (product == null) return null;

            product.Reactivate();
            await _productRepository.UpdateAsync(product);
            await _unitOfWork.CompleteAsync();
            return product;
        }
    }
}
