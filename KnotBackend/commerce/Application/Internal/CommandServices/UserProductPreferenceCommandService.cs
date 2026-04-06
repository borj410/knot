using KnotBackend.commerce.Domain.Model.Entities;
using KnotBackend.commerce.Domain.Model.ValueObjects;
using KnotBackend.commerce.Domain.Repositories;
using KnotBackend.commerce.Domain.Services;
using KnotBackend.shared.Domain.Repositories;
using KnotBackend.users.Interfaces.ACL;

namespace KnotBackend.commerce.Application.Internal.CommandServices;

public class UserProductPreferenceCommandService : IUserProductPreferenceCommandService
{
    private readonly IUserProductPreferenceRepository _userProductPreferenceRepository;
    private readonly IProductRepository _productRepository;
    private readonly IUserCustomerContextFacade _userCustomerContextFacade;
    private readonly IUnitOfWork _unitOfWork;

    public UserProductPreferenceCommandService(
        IUserProductPreferenceRepository userProductPreferenceRepository,
        IProductRepository productRepository,
        IUserCustomerContextFacade userCustomerContextFacade,
        IUnitOfWork unitOfWork)
    {
        _userProductPreferenceRepository = userProductPreferenceRepository;
        _productRepository = productRepository;
        _userCustomerContextFacade = userCustomerContextFacade;
        _unitOfWork = unitOfWork;
    }

    public async Task AddPreferenceAsync(int userCustomerId, int productId, UserProductPreferenceType type)
    {
        var userExists = await _userCustomerContextFacade.ExistsUserCustomerById(userCustomerId);
        if (!userExists)
        {
            throw new ArgumentException($"UserCustomer with ID {userCustomerId} not found.");
        }

        var product = await _productRepository.GetByIdAsync(productId);
        if (product == null || !product.IsActive)
        {
            throw new ArgumentException($"Product with ID {productId} not found.");
        }

        var alreadyExists = await _userProductPreferenceRepository.ExistsAsync(userCustomerId, productId, type);
        if (alreadyExists)
        {
            throw new InvalidOperationException($"Preference already exists for product {productId}.");
        }

        var oppositeType = type == UserProductPreferenceType.Favorite
            ? UserProductPreferenceType.Excluded
            : UserProductPreferenceType.Favorite;

        var opposite = await _userProductPreferenceRepository.FindAsync(userCustomerId, productId, oppositeType);
        if (opposite != null)
        {
            await _userProductPreferenceRepository.DeleteAsync(opposite);
        }

        var preference = new UserProductPreference(userCustomerId, productId, type);
        await _userProductPreferenceRepository.AddAsync(preference);
        await _unitOfWork.CompleteAsync();
    }

    public async Task RemovePreferenceAsync(int userCustomerId, int productId, UserProductPreferenceType type)
    {
        var preference = await _userProductPreferenceRepository.FindAsync(userCustomerId, productId, type);
        if (preference == null)
        {
            throw new InvalidOperationException($"Preference does not exist for product {productId}.");
        }

        await _userProductPreferenceRepository.DeleteAsync(preference);
        await _unitOfWork.CompleteAsync();
    }
}