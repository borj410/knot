using AutoMapper;
using KnotBackend.commerce.Domain.Model.Aggregates;
using KnotBackend.commerce.Domain.Model.Entities;
using KnotBackend.commerce.Domain.Model.Queries;
using KnotBackend.commerce.Domain.Model.ValueObjects;
using KnotBackend.commerce.Domain.Repositories;
using KnotBackend.commerce.Domain.Services;
using KnotBackend.commerce.Interfaces.REST.Resources;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KnotBackend.commerce.Interfaces.REST.Controllers
{
    [Authorize(Roles = "UserCustomer,Admin")]
    [ApiController]
    [Route("api/v1/recommendations")]
    [Produces("application/json")]
    public class RecommendationsController : ControllerBase
    {
        private readonly IRecommendationQueryService _recommendationQueryService;
        private readonly IUserProductPreferenceCommandService _userProductPreferenceCommandService;
        private readonly IUserProductPreferenceRepository _userProductPreferenceRepository;
        private readonly IProductRepository _productRepository;
        private readonly IMapper _mapper;

        public RecommendationsController(
            IRecommendationQueryService recommendationQueryService,
            IUserProductPreferenceCommandService userProductPreferenceCommandService,
            IUserProductPreferenceRepository userProductPreferenceRepository,
            IProductRepository productRepository,
            IMapper mapper)
        {
            _recommendationQueryService = recommendationQueryService;
            _userProductPreferenceCommandService = userProductPreferenceCommandService;
            _userProductPreferenceRepository = userProductPreferenceRepository;
            _productRepository = productRepository;
            _mapper = mapper;
        }

        [HttpGet("users/{userCustomerId:int}")]
        public async Task<ActionResult<RecommendationResource>> GetUserRecommendations(int userCustomerId)
        {
            try
            {
                var recommendation = await _recommendationQueryService.Handle(new GetUserRecommendationsQuery(userCustomerId));
                if (!recommendation.RecommendedProducts.Any())
                {
                    var empty = new Recommendation(userCustomerId, new List<Product>());
                    return Ok(_mapper.Map<RecommendationResource>(empty));
                }

                return Ok(_mapper.Map<RecommendationResource>(recommendation));
            }
            catch (ArgumentException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        [HttpPost("users/{userCustomerId:int}/favorites/{productId:int}")]
        public async Task<IActionResult> AddFavorite(int userCustomerId, int productId)
        {
            try
            {
                await _userProductPreferenceCommandService.AddPreferenceAsync(userCustomerId, productId, UserProductPreferenceType.Favorite);
                return Ok(new { message = "Product added to favorites." });
            }
            catch (ArgumentException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }

        [HttpDelete("users/{userCustomerId:int}/favorites/{productId:int}")]
        public async Task<IActionResult> RemoveFavorite(int userCustomerId, int productId)
        {
            try
            {
                await _userProductPreferenceCommandService.RemovePreferenceAsync(userCustomerId, productId, UserProductPreferenceType.Favorite);
                return Ok(new { message = "Product removed from favorites." });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }

        [HttpPost("users/{userCustomerId:int}/exclusions/{productId:int}")]
        public async Task<IActionResult> AddExclusion(int userCustomerId, int productId)
        {
            try
            {
                await _userProductPreferenceCommandService.AddPreferenceAsync(userCustomerId, productId, UserProductPreferenceType.Excluded);
                return Ok(new { message = "Product added to exclusions." });
            }
            catch (ArgumentException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }

        [HttpDelete("users/{userCustomerId:int}/exclusions/{productId:int}")]
        public async Task<IActionResult> RemoveExclusion(int userCustomerId, int productId)
        {
            try
            {
                await _userProductPreferenceCommandService.RemovePreferenceAsync(userCustomerId, productId, UserProductPreferenceType.Excluded);
                return Ok(new { message = "Product removed from exclusions." });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }

        [HttpGet("users/{userCustomerId:int}/exclusions")]
        public async Task<ActionResult<IEnumerable<ProductResource>>> GetExclusions(int userCustomerId)
        {
            var preferences = await _userProductPreferenceRepository.GetByUserIdAsync(userCustomerId);
            var excludedIds = preferences
                .Where(p => p.Type == UserProductPreferenceType.Excluded)
                .Select(p => p.ProductId)
                .ToHashSet();

            var products = await _productRepository.GetAllAsync();
            var excludedProducts = products.Where(p => excludedIds.Contains(p.Id));

            return Ok(_mapper.Map<IEnumerable<ProductResource>>(excludedProducts));
        }
    }
}
