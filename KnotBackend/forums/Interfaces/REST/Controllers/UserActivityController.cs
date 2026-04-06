using AutoMapper;
using KnotBackend.forums.Application.Internal;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Net.Mime;
using System.Threading.Tasks;
using KnotBackend.forums.Domain.Services;
using KnotBackend.forums.Interfaces.REST.Resources;

namespace KnotBackend.forums.Interfaces.REST.Controllers
{
    [Authorize(Roles="UserCustomer,Admin")]
    [ApiController]
    [Route("api/v1/users/{userId}/activity")]
    [Produces(MediaTypeNames.Application.Json)]
    public class UserActivityController : ControllerBase
    {
        private readonly IPostQueryService _postQueryService;
        private readonly IForumQueryService _forumQueryService;
        private readonly ICommentQueryService _commentQueryService;
        private readonly IMapper _mapper;

        public UserActivityController(
            IPostQueryService postQueryService,
            IForumQueryService forumQueryService,
            ICommentQueryService commentQueryService,
            IMapper mapper)
        {
            _postQueryService = postQueryService;
            _forumQueryService = forumQueryService;
            _commentQueryService = commentQueryService;
            _mapper = mapper;
        }

        /// <summary>
        /// Returns posts created by the specified user.
        /// </summary>
        [HttpGet("posts")]
        [ProducesResponseType(typeof(IEnumerable<PostResource>), 200)]
        public async Task<IActionResult> GetPostsByUserId(int userId)
        {
            var posts = await _postQueryService.GetPostsByUserIdAsync(userId);
            var postResources = _mapper.Map<IEnumerable<PostResource>>(posts);
            return Ok(postResources);
        }

        /// <summary>
        /// Returns comments created by the specified user.
        /// </summary>
        [HttpGet("comments")]
        [ProducesResponseType(typeof(IEnumerable<CommentResource>), 200)]
        public async Task<IActionResult> GetCommentsByUserId(int userId)
        {
            var comments = await _commentQueryService.GetCommentsByUserIdAsync(userId);
            var commentResources = _mapper.Map<IEnumerable<CommentResource>>(comments);
            return Ok(commentResources);
        }
        
        /// <summary>
        /// Returns forums owned by the specified user.
        /// </summary>
        [HttpGet("owned-forums")]
        [ProducesResponseType(typeof(IEnumerable<ForumResource>), 200)]
        public async Task<IActionResult> GetOwnedForumsByUserId(int userId)
        {
            var forums = await _forumQueryService.GetForumsByOwnerIdAsync(userId);
            var forumResources = _mapper.Map<IEnumerable<ForumResource>>(forums);
            return Ok(forumResources);
        }
    }
}