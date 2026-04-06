using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Net.Mime; 
using System;
using KnotBackend.forums.Domain.Model.Aggregates;
using KnotBackend.forums.Domain.Model.Commands;
using KnotBackend.forums.Domain.Model.Queries;
using KnotBackend.forums.Domain.Model.ValueObjects;
using KnotBackend.forums.Domain.Services;
using KnotBackend.forums.Interfaces.REST.Resources;
using Microsoft.AspNetCore.Authorization;
using Swashbuckle.AspNetCore.Annotations;
using KnotBackend.shared.Infrastructure.Authentication;

namespace KnotBackend.forums.Interfaces.REST.Controllers
{
    /// <summary>
    /// REST API controller for post operations.
    /// </summary>
    [Authorize(Roles = "UserCustomer,Admin")]
    [ApiController]
    [Route("api/v1/posts")] 
    [Produces(MediaTypeNames.Application.Json)]
    public class PostController : ControllerBase
    {
        private readonly IPostCommandService _postCommandService;
        private readonly IPostQueryService _postQueryService;
        private readonly IPostReactionCommandService _postReactionCommandService;
        private readonly IPostReactionQueryService _postReactionQueryService;
        private readonly IMapper _mapper;

        /// <summary>
        /// Initializes a new instance of the <see cref="PostController"/> class.
        /// </summary>
        public PostController(IPostCommandService postCommandService, IPostQueryService postQueryService, IPostReactionCommandService postReactionCommandService, IPostReactionQueryService postReactionQueryService, IMapper mapper)
        {
            _postCommandService = postCommandService;
            _postQueryService = postQueryService;
            _postReactionCommandService = postReactionCommandService;
            _postReactionQueryService = postReactionQueryService;
            _mapper = mapper;
        }

        /// <summary>
        /// Creates a new post in a forum.
        /// </summary>
        [HttpPost("forums/{forumId}")] 
        [SwaggerOperation(
            Summary= "Create a post in a forum.",
            Description= "Creates a new post in an existing forum."
        )]
        [ProducesResponseType(typeof(PostResource), 201)]
        [ProducesResponseType(400)]
        public async Task<ActionResult<PostResource>> CreatePost(int forumId, [FromBody] CreatePostResource resource)
        {
            var createPostCommand = new CreatePostCommand(
                forumId,
                User.GetUserIdFromJwt(), 
                resource.Content,
                resource.Img ?? string.Empty
            );

            Post post;
            try
            {
                post = await _postCommandService.Handle(createPostCommand);
            }
            catch (ArgumentException ex) 
            {
                return BadRequest(new { message = ex.Message });
            }
            
            if (post == null)
            {
                // Defensive fallback in case service validation did not throw.
                return BadRequest(new { message = "Could not create post." });
            }

            var postResource = _mapper.Map<PostResource>(post);
            
            return CreatedAtAction(nameof(GetPostById), new { id = post.Id }, postResource);
        }

        /// <summary>
        /// Returns a post by ID.
        /// </summary>
        [HttpGet("{id}")]
        [SwaggerOperation(
            Summary= "Get a post by ID.",
            Description= "Returns a post by its ID."
        )]
        [ProducesResponseType(typeof(PostResource), 200)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<PostResource>> GetPostById(int id)
        {
            var post = await _postQueryService.Handle(new GetPostByIdQuery(id));
            if (post == null)
            {
                return NotFound();
            }
            var postResource = _mapper.Map<PostResource>(post);
            return Ok(postResource);
        }

        /// <summary>
        /// Returns all posts.
        /// </summary>
        [HttpGet]
        [SwaggerOperation(
            Summary= "Get all posts.",
            Description= "Returns all posts."
            
        )]
        [ProducesResponseType(typeof(IEnumerable<PostResource>), 200)]
        public async Task<ActionResult<IEnumerable<PostResource>>> GetAllPosts()
        {
            var posts = await _postQueryService.Handle(new GetAllPostsQuery());
            var postResources = _mapper.Map<IEnumerable<PostResource>>(posts);
            return Ok(postResources);
        }
        
        /// <summary>
        /// Returns posts for a specific forum.
        /// </summary>
        [HttpGet("forum/{forumId}")] 
        [SwaggerOperation(
            Summary = "Get posts by forum.",
            Description = "Returns posts for the specified forum."
        )]
        [ProducesResponseType(typeof(IEnumerable<PostResource>), 200)]
        public async Task<ActionResult<IEnumerable<PostResource>>> GetPostsByForumId(int forumId)
        {
            var query = new GetPostsByForumIdQuery(forumId);
            var posts = await _postQueryService.Handle(query);

            if (posts == null) 
            {
                return Ok(Enumerable.Empty<PostResource>()); 
            }

            var resources = _mapper.Map<IEnumerable<PostResource>>(posts);
            return Ok(resources);
        }
        
        /// <summary>
        /// Updates an existing post.
        /// </summary>
        [HttpPut("{id}")]
        [SwaggerOperation(
            Summary = "Update a post.",
            Description = "Updates post content. Only the author can perform this operation."
        )]
        [ProducesResponseType(typeof(PostResource), 200)]
        [ProducesResponseType(404)]
        [ProducesResponseType(400)]
        public async Task<ActionResult<PostResource>> UpdatePost(int id, [FromBody] UpdatePostResource resource)
        {
            var command = new UpdatePostCommand(
                PostId: id,
                UserId: User.GetUserIdFromJwt(),
                Content: resource.Content,
                Img: resource.Img ?? string.Empty
            );

            try
            {
                var post = await _postCommandService.Handle(command);
                var postResource = _mapper.Map<PostResource>(post);
                return Ok(postResource);
            }
            catch (ArgumentException ex) when (ex.Message.Contains("not found"))
            {
                return NotFound(new { message = ex.Message });
            }
            catch (ApplicationException ex) when (ex.Message.Contains("not the author"))
            {
                return BadRequest(new { message = ex.Message }); 
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = $"An unexpected error occurred: {ex.Message}" });
            }
        }
        
        /// <summary>
        /// Deletes a post.
        /// </summary>
        [HttpDelete("{id}")]
        [SwaggerOperation(
            Summary = "Delete a post.",
            Description = "Deletes a post. Allowed for the author or forum owner."
        )]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> DeletePost(int id)
        {
            var post = await _postQueryService.Handle(new GetPostByIdQuery(id));
            if (post == null)
            {
                return NotFound(new { message = $"Post with ID {id} not found." });
            }

            var command = new DeletePostCommand(
                PostId: id,
                UserId: User.GetUserIdFromJwt()
            );

            try
            {
                bool result = await _postCommandService.Handle(command);
                
                if (!result)
                {
                    return NotFound(new { message = $"Post with ID {id} not found." });
                }

                return NoContent();
            }
            catch (ApplicationException ex) when (ex.Message.Contains("not the author") || ex.Message.Contains("not the owner"))
            {
                return BadRequest(new { message = ex.Message }); 
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = $"An unexpected error occurred: {ex.Message}" });
            }
        }
        
        /// <summary>
        /// Checks whether a user is the author of a post.
        /// </summary>
        [HttpGet("{postId}/author/{userId}/is-author")]
        [SwaggerOperation(
            Summary= "Check post author.",
            Description= "Checks whether a user is the author of a post."
        )]
        [ProducesResponseType(typeof(object), 200)]
        public async Task<ActionResult<object>> CheckPostAuthor(int postId, int userId)
        {
            var query = new CheckPostAuthorQuery(postId, userId);
            var isAuthor = await _postQueryService.Handle(query);

            return Ok(new { isAuthor = isAuthor });
        }
        
        /// <summary>
        /// Creates, updates, or removes a user reaction for a post.
        /// </summary>
        [HttpPost("{postId}/reactions")]
        [SwaggerOperation(
            Summary = "React to a post.",
            Description = "Creates, updates, or removes a user reaction for a post."
        )]
        [ProducesResponseType(typeof(PostReactionResource), 201)]
        [ProducesResponseType(204)]
        [ProducesResponseType(400)]
        public async Task<ActionResult> ReactToPost(int postId, [FromBody] ReactToPostResource resource)
        {
            var command = new PostReactionCommand(
                UserId: User.GetUserIdFromJwt(),
                PostId: postId,
                Type: resource.Type
            );

            try
            {
                var reaction = await _postReactionCommandService.Handle(command);

                if (reaction == null)
                {
                    return NoContent();
                }

                var reactionResource = _mapper.Map<PostReactionResource>(reaction); 
                
                return Created(string.Empty, reactionResource); 
            }
            catch (ArgumentException ex) when (ex.Message.Contains("Post with ID"))
            {
                return NotFound(new { message = ex.Message }); 
            }
            catch (ArgumentException ex) 
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = $"An unexpected error occurred: {ex.Message}" });
            }
        }
        
        /// <summary>
        /// Returns like and dislike counts for a post.
        /// </summary>
        [HttpGet("{postId}/reactions/counts")]
        [SwaggerOperation(Summary = "Get post reaction counts.")]
        [ProducesResponseType(typeof(ReactionCountsResource), 200)]
        public async Task<ActionResult<ReactionCountsResource>> GetPostReactionCounts(int postId)
        {
            var query = new GetReactionCountsQuery(postId);
            var (likes, dislikes) = await _postReactionQueryService.Handle(query);

            var resource = new ReactionCountsResource(likes, dislikes);
            return Ok(resource);
        }
        
        /// <summary>
        /// Returns a user's reaction status for a post.
        /// </summary>
        [HttpGet("{postId}/user/me/reaction-status")]
        [SwaggerOperation(Summary = "Get user reaction status for a post.")]
        [ProducesResponseType(typeof(UserReactionStatusResource), 200)]
        public async Task<ActionResult<UserReactionStatusResource>> GetUserReactionStatus(int postId)
        {
            var userId = User.GetUserIdFromJwt();
            var query = new GetUserReactionStatusQuery(userId, postId);
            var reactionType = await _postReactionQueryService.Handle(query);

            var resource = new UserReactionStatusResource(reactionType);
            return Ok(resource);
        }
        
        /// <summary>
        /// Returns posts liked by a user.
        /// </summary>
        [HttpGet("user/me/liked")]
        [SwaggerOperation(Summary = "Get posts liked by a user.")]
        [ProducesResponseType(typeof(IEnumerable<PostResource>), 200)]
        public async Task<ActionResult<IEnumerable<PostResource>>> GetLikedPosts()
        {
            var userId = User.GetUserIdFromJwt();
            var query = new GetPostsByReactionTypeQuery(userId, ReactionType.Like);
            var posts = await _postReactionQueryService.Handle(query);
            
            var resources = _mapper.Map<IEnumerable<PostResource>>(posts);
            return Ok(resources);
        }
        
        /// <summary>
        /// Returns posts disliked by a user.
        /// </summary>
        [HttpGet("user/me/disliked")]
        [SwaggerOperation(Summary = "Get posts disliked by a user.")]
        [ProducesResponseType(typeof(IEnumerable<PostResource>), 200)]
        public async Task<ActionResult<IEnumerable<PostResource>>> GetDislikedPosts()
        {
            var userId = User.GetUserIdFromJwt();
            var query = new GetPostsByReactionTypeQuery(userId, ReactionType.Dislike);
            var posts = await _postReactionQueryService.Handle(query);
            
            var resources = _mapper.Map<IEnumerable<PostResource>>(posts);
            return Ok(resources);
        }
    }
}