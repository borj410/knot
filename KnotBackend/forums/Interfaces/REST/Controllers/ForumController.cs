using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System;
using Swashbuckle.AspNetCore.Annotations;
using System.Net.Mime;
using KnotBackend.forums.Domain.Model.Aggregates;
using KnotBackend.forums.Domain.Model.Commands;
using KnotBackend.forums.Domain.Model.Queries;
using KnotBackend.forums.Domain.Services;
using KnotBackend.forums.Interfaces.REST.Resources;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http; 
using KnotBackend.shared.Infrastructure.Authentication;

namespace KnotBackend.forums.Interfaces.REST.Controllers
{
    /// <summary>
    /// REST API controller for forum operations.
    /// </summary>
    [Authorize(Roles = "UserCustomer,Admin")]
    [ApiController]
    [Route("api/v1/forums")]
    [Produces(MediaTypeNames.Application.Json)] 
    public class ForumsController : ControllerBase
    {
        private readonly IForumCommandService _forumCommandService;
        private readonly IForumQueryService _forumQueryService;
        private readonly IUserForumCommandService _userForumCommandService; 
        private readonly IMapper _mapper;

        /// <summary>
        /// Initializes a new instance of the <see cref="ForumsController"/> class.
        /// </summary>
        public ForumsController(
            IForumCommandService forumCommandService,
            IForumQueryService forumQueryService,
            IUserForumCommandService userForumCommandService, 
            IMapper mapper)
        {
            _forumCommandService = forumCommandService;
            _forumQueryService = forumQueryService;
            _userForumCommandService = userForumCommandService; 
            _mapper = mapper;
        }

        /// <summary>
        /// Creates a new forum.
        /// </summary>
        [HttpPost]
        [SwaggerOperation(
            Summary= "Create a new forum.",
            Description= "Creates a new forum."
        )]
        [ProducesResponseType(typeof(ForumResource), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ForumResource>> CreateForum([FromBody] CreateForumResource resource)
        {
            var command = new CreateForumCommand(
                resource.Name,
                resource.Description,
                resource.Type,
                User.GetUserIdFromJwt(),
                resource.Image ?? string.Empty,
                resource.Banner ?? string.Empty
            );
            var forum = await _forumCommandService.Handle(command);

            if (forum == null)
            {
                return BadRequest("Could not create forum. Check provided data.");
            }

            var forumResource = _mapper.Map<Forum, ForumResource>(forum);
            return CreatedAtAction(nameof(GetForumById), new { id = forumResource.Id }, forumResource);
        }

        /// <summary>
        /// Returns all forums.
        /// </summary>
        [HttpGet]
        [SwaggerOperation(
            Summary= "Get all forums.",
            Description= "Returns all forums."
            
        )]
        [ProducesResponseType(typeof(IEnumerable<ForumResource>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<ForumResource>>> GetAllForums()
        {
            var query = new GetAllForumsQuery();
            var forums = await _forumQueryService.Handle(query);
            var forumResources = _mapper.Map<IEnumerable<Forum>, IEnumerable<ForumResource>>(forums);
            return Ok(forumResources);
        }

        /// <summary>
        /// Returns a forum by ID.
        /// </summary>
        [HttpGet("{id}")]
        [SwaggerOperation(
            Summary= "Get a forum by ID.",
            Description= "Returns a forum by its ID."
        )]
        [ProducesResponseType(typeof(ForumResource), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ForumResource>> GetForumById(int id)
        {
            var query = new GetForumByIdQuery(id);
            var forum = await _forumQueryService.Handle(query);

            if (forum == null)
            {
                return NotFound();
            }

            var forumResource = _mapper.Map<Forum, ForumResource>(forum);
            return Ok(forumResource);
        }

        /// <summary>
        /// Adds a user as a member of a forum.
        /// </summary>
        [HttpPost("join")]
        [SwaggerOperation(
            Summary= "Join a forum.",
            Description= "Adds a user to an existing forum."
        )]
        [ProducesResponseType(typeof(UserForumResource), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<UserForumResource>> JoinForum([FromBody] JoinForumResource resource)
        {
            var command = new JoinForumCommand(User.GetUserIdFromJwt(), resource.ForumId);
            try
            {
                var userForum = await _userForumCommandService.Handle(command);
                var userForumResource = _mapper.Map<UserForum, UserForumResource>(userForum);
                return CreatedAtAction(nameof(JoinForum), userForumResource);
            }
            catch (ApplicationException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "An unexpected error occurred while trying to join the forum.");
            }
        }

        /// <summary>
        /// Removes a user from a forum.
        /// </summary>
        [HttpDelete("{forumId:int}/members/me")]
        [SwaggerOperation(
            Summary = "Leave a forum.",
            Description = "Removes a user from a forum."
        )]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)] 
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> LeaveForum(int forumId)
        {
            var command = new LeaveForumCommand(User.GetUserIdFromJwt(), forumId);
            try
            {
                var result = await _userForumCommandService.Handle(command);

                if (!result)
                {
                    return NotFound($"Membership not found for the current user in Forum ID {forumId}.");
                }

                return NoContent(); 
            }
            catch (ApplicationException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"An unexpected error occurred: {ex.Message}");
            }
        }
        
        /// <summary>
        /// Checks whether a user is a member of a forum.
        /// </summary>
        [HttpGet("{forumId}/members/{userId}/is-member")]
        [SwaggerOperation(
            Summary= "Check forum membership.",
            Description= "Checks whether a user is currently a member of a forum."
        )]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        public async Task<ActionResult<object>> CheckUserJoined(int forumId, int userId)
        {
            var query = new CheckUserJoinedQuery(userId, forumId);
            var isMember = await _forumQueryService.Handle(query);
            return Ok(new { isMember = isMember });
        }
        
        /// <summary>
        /// Checks whether a user is the owner of a forum.
        /// </summary>
        [HttpGet("{forumId}/owner/{userId}/is-owner")]
        [SwaggerOperation(
            Summary= "Check forum ownership.",
            Description= "Checks whether a user is the owner of a forum."
        )]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        public async Task<ActionResult<object>> CheckUserOwner(int forumId, int userId)
        {
            var query = new CheckUserOwnerQuery(userId, forumId);
            var isOwner = await _forumQueryService.Handle(query);
            return Ok(new { isOwner = isOwner });
        }
        
        /// <summary>
        /// Updates an existing forum.
        /// </summary>
        [HttpPut("{id}")]
        [SwaggerOperation(
        Summary= "Update a forum.",
        Description= "Updates forum details. Only the owner can perform this operation."
        )]
        [ProducesResponseType(typeof(ForumResource), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ForumResource>> UpdateForum(int id, [FromBody] UpdateForumResource resource)
        {
            var command = new UpdateForumCommand(
                ForumId: id,
                UserCustomerId: User.GetUserIdFromJwt(),
                Name: resource.Name,
                Description: resource.Description,
                Type: resource.Type,
                Image: resource.Image,
                Banner: resource.Banner
                );
            try
            { 
                var forum = await _forumCommandService.Handle(command);
                var forumResource = _mapper.Map<ForumResource>(forum);
                return Ok(forumResource);
            }
            catch (ArgumentException ex) when (ex.Message.Contains("not found"))
            {
                return NotFound(new { message = ex.Message });
            }
            catch (ApplicationException ex) when (ex.Message.Contains("not the owner"))
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (ArgumentException ex) 
            { 
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"An unexpected error occurred: {ex.Message}");
            }
        }
        
        /// <summary>
        /// Deletes a forum.
        /// </summary>
        [HttpDelete("{id}")] 
        [SwaggerOperation(
        Summary= "Delete a forum.",
        Description= "Deletes a forum. Only the owner can perform this operation."
        )]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> DeleteForum(int id)
        {
            var command = new DeleteForumCommand(UserCustomerId: User.GetUserIdFromJwt(), ForumId: id);
            try
            {
                bool result = await _forumCommandService.Handle(command);
                if (!result)
                {
                    return NotFound(new { message = $"Forum with ID {id} not found." });
                }
                return NoContent();
            }
            catch (ApplicationException ex) when (ex.Message.Contains("not the owner"))
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"An unexpected error occurred: {ex.Message}");
            }
        }
        
        /// <summary>
        /// Returns forum details with owner and members.
        /// </summary>
        [HttpGet("{forumId}/members/list")]
        [SwaggerOperation(
        Summary= "Get forum members details.",
        Description= "Returns the forum owner and members list."
        )]
        [ProducesResponseType(typeof(ForumMembersDetailsResource), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [AllowAnonymous]
        public async Task<ActionResult<ForumMembersDetailsResource>> GetForumMembersDetails(int forumId)
        {
            var query = new GetForumMembersQuery (forumId);
            
            try
            {
                var detailsResource = await _forumQueryService.Handle(query);

                if (detailsResource == null)
                {
                    return NotFound(new { message = $"Forum with ID {forumId} not found." });
                }

                var ownerResource = new UserSummaryResource(
                    detailsResource.Owner.UserId,
                    detailsResource.Owner.Username,
                    detailsResource.Owner.Icon
                );

                var membersResource = detailsResource.Members.Select(m =>
                    new UserSummaryResource(m.UserId, m.Username, m.Icon)
                );

                var response = new ForumMembersDetailsResource(
                    detailsResource.ForumId,
                    ownerResource,
                    membersResource
                );

                return Ok(response);
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"An unexpected error occurred: {ex.Message}");
            }
        }
    }
}