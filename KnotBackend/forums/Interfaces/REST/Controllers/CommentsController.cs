using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using System.Collections.Generic;
using System.Net.Mime;
using System.Threading.Tasks;
using KnotBackend.forums.Domain.Model.Commands;
using KnotBackend.forums.Domain.Model.Queries;
using KnotBackend.forums.Domain.Services;
using KnotBackend.forums.Interfaces.REST.Resources;
using Microsoft.AspNetCore.Authorization;
using KnotBackend.shared.Infrastructure.Authentication;

namespace KnotBackend.forums.Interfaces.REST.Controllers
{
    [ApiController]
    [Authorize(Roles = "UserCustomer,Admin")]
    [Route("api/v1/comments")]
    [Produces(MediaTypeNames.Application.Json)]
    public class CommentsController : ControllerBase
    {
        private readonly ICommentCommandService _commentCommandService;
        private readonly ICommentQueryService _commentQueryService;
        private readonly IMapper _mapper;

        public CommentsController(
            ICommentCommandService commentCommandService,
            ICommentQueryService commentQueryService,
            IMapper mapper)
        {
            _commentCommandService = commentCommandService;
            _commentQueryService = commentQueryService;
            _mapper = mapper;
        }
        
        [HttpPost]
        [SwaggerOperation(Summary = "Create a new comment.")]
        [ProducesResponseType(typeof(CommentResource), 201)]
        [ProducesResponseType(typeof(string), 400)]
        public async Task<ActionResult<CommentResource>> CreateComment(
            [FromBody] CreateCommentResource resource)
        {
            var userId = User.GetUserIdFromJwt();
            var command = new CreateCommentCommand(
                resource.PostId,
                userId,
                resource.Content
            );
            
            var comment = await _commentCommandService.Handle(command);
            
            var commentResource = _mapper.Map<CommentResource>(comment);
            return StatusCode(201, commentResource);
        }
        
        [HttpDelete("{commentId}")]
        [SwaggerOperation(Summary = "Delete a comment by ID (author or forum owner only).")]
        [ProducesResponseType(204)]
        [ProducesResponseType(typeof(string), 403)]
        [ProducesResponseType(typeof(string), 404)]
        public async Task<ActionResult> DeleteComment(int commentId)
        {
            var userId = User.GetUserIdFromJwt();
            var command = new DeleteCommentCommand(commentId, userId);
            
            try
            {
                var result = await _commentCommandService.Handle(command);
                if (!result)
                {
                    return NotFound($"Comment with ID {commentId} not found.");
                }
                return NoContent();
            }
            catch (ApplicationException ex)
            {
                return StatusCode(403, ex.Message);
            }
        }
        
        [HttpGet("/api/v1/posts/{postId}/comments")]
        [SwaggerOperation(Summary = "List all comments for a post.")]
        [ProducesResponseType(typeof(IEnumerable<CommentResource>), 200)]
        public async Task<ActionResult<IEnumerable<CommentResource>>> GetCommentsByPostId(int postId)
        {
            var query = new GetCommentsByPostIdQuery(postId);
            var comments = await _commentQueryService.Handle(query);
            
            var resources = _mapper.Map<IEnumerable<CommentResource>>(comments);
            return Ok(resources);
        }
    }
}