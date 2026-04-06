using AutoMapper;
using KnotBackend.commerce.Domain.Model.Commands;
using KnotBackend.commerce.Domain.Model.Queries;
using KnotBackend.commerce.Domain.Services;
using KnotBackend.commerce.Interfaces.REST.Resources;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using KnotBackend.shared.Infrastructure.Authentication;

namespace KnotBackend.commerce.Interfaces.REST.Controllers
{
    [Authorize(Roles = "UserCustomer,Admin")]
    [ApiController]
    [Route("api/v1/reviews")]
    [Produces("application/json")]
    public class ReviewsController : ControllerBase
    {
        private readonly IReviewCommandService _reviewCommandService;
        private readonly IReviewQueryService _reviewQueryService;
        private readonly IMapper _mapper;

        public ReviewsController(IReviewCommandService reviewCommandService, IReviewQueryService reviewQueryService, IMapper mapper)
        {
            _reviewCommandService = reviewCommandService;
            _reviewQueryService = reviewQueryService;
            _mapper = mapper;
        }

        [HttpPost]
        public async Task<ActionResult<ReviewResource>> CreateReview([FromBody] CreateReviewResource resource)
        {
            try
            {
                var userCustomerId = User.GetUserIdFromJwt();
                var command = new CreateReviewCommand(resource.ProductId, userCustomerId, resource.Content, resource.Stars);
                var review = await _reviewCommandService.Handle(command);
                return CreatedAtAction(nameof(GetReviewById), new { id = review.Id }, _mapper.Map<ReviewResource>(review));
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ReviewResource>>> GetAllReviews()
        {
            var reviews = await _reviewQueryService.Handle(new GetAllReviewsQuery());
            return Ok(_mapper.Map<IEnumerable<ReviewResource>>(reviews));
        }

        [AllowAnonymous]
        [HttpGet("{id:int}")]
        public async Task<ActionResult<ReviewResource>> GetReviewById(int id)
        {
            var review = await _reviewQueryService.Handle(new GetReviewByIdQuery(id));
            if (review == null) return NotFound();
            return Ok(_mapper.Map<ReviewResource>(review));
        }

        [AllowAnonymous]
        [HttpGet("product/{productId:int}")]
        public async Task<ActionResult<IEnumerable<ReviewResource>>> GetReviewsByProductId(int productId)
        {
            var reviews = await _reviewQueryService.Handle(new GetReviewsByProductIdQuery(productId));
            return Ok(_mapper.Map<IEnumerable<ReviewResource>>(reviews));
        }

        [AllowAnonymous]
        [HttpGet("/api/v1/users/{userCustomerId:int}/reviews")]
        public async Task<ActionResult<IEnumerable<ReviewResource>>> GetReviewsByUserId(int userCustomerId)
        {
            var reviews = await _reviewQueryService.GetReviewsByUserIdAsync(userCustomerId);
            return Ok(_mapper.Map<IEnumerable<ReviewResource>>(reviews));
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<ReviewResource>> UpdateReview(int id, [FromBody] UpdateReviewResource resource)
        {
            var userCustomerId = User.GetUserIdFromJwt();
            try
            {
                var command = new UpdateReviewCommand(id, userCustomerId, resource.Content, resource.Stars);
                var review = await _reviewCommandService.Handle(command);
                return Ok(_mapper.Map<ReviewResource>(review));
            }
            catch (ArgumentException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (UnauthorizedAccessException ex)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new { message = ex.Message });
            }
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteReview(int id)
        {
            var userCustomerId = User.GetUserIdFromJwt();
            try
            {
                var deleted = await _reviewCommandService.Handle(new DeleteReviewCommand(id, userCustomerId));
                if (!deleted) return NotFound();
                return NoContent();
            }
            catch (UnauthorizedAccessException ex)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new { message = ex.Message });
            }
        }

    }
}
