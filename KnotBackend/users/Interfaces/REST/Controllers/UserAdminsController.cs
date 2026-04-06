using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using KnotBackend.users.Domain.Model.Commands;
using KnotBackend.users.Domain.Model.Queries;
using KnotBackend.users.Domain.Services;
using KnotBackend.users.Interfaces.ACL;
using KnotBackend.users.Interfaces.REST.Resources;
using Microsoft.AspNetCore.Authorization;
using Swashbuckle.AspNetCore.Annotations;

namespace KnotBackend.users.Interfaces.REST.Controllers
{
    /// <summary>
    /// REST API controller for user-admin operations.
    /// </summary>
    [Authorize(Roles = "UserCustomer,Admin")]
    [ApiController]
    [Route("api/v1/useradmins")]
    public class UserAdminsController : ControllerBase
    {
        private readonly IUserAdminCommandService _userAdminCommandService;
        private readonly IUserAdminQueryService _userAdminQueryService;
        private readonly IUserAdminContextFacade _userAdminContextFacade;
        private readonly IMapper _mapper;

        /// <summary>
        /// Initializes a new instance of the <see cref="UserAdminsController"/> class.
        /// </summary>
        public UserAdminsController(
            IUserAdminCommandService userAdminCommandService,
            IUserAdminQueryService userAdminQueryService,
            IUserAdminContextFacade userAdminContextFacade,
            IMapper mapper)
        {
            _userAdminCommandService = userAdminCommandService;
            _userAdminQueryService = userAdminQueryService;
            _userAdminContextFacade = userAdminContextFacade;
            _mapper = mapper;
        }

        /// <summary>
        /// Checks whether the specified user ID belongs to an admin account.
        /// </summary>
        [AllowAnonymous]
        [HttpGet("{id:int}/check-admin")]
        [SwaggerOperation(
            Summary = "Check admin by user ID.",
            Description = "Returns true when the given user ID belongs to an admin account."
        )]
        [ProducesResponseType(typeof(object), 200)]
        public async Task<ActionResult<object>> CheckAdmin(int id)
        {
            var isAdmin = await _userAdminContextFacade.ExistsUserAdminById(id);
            return Ok(new { isAdmin });
        }

        /// <summary>
        /// Returns all user admins.
        /// </summary>
        [HttpGet]
        [SwaggerOperation(
            Summary= "Get all user admins.",
            Description= "Returns all user admins."
            
        )]
        [ProducesResponseType(typeof(IEnumerable<UserAdminResource>), 200)]
        public async Task<ActionResult<IEnumerable<UserAdminResource>>> GetAllUserAdmins()
        {
            var query = new GetAllUserAdminQuery();
            var userAdmins = await _userAdminQueryService.Handle(query);
            var userAdminResources = _mapper.Map<IEnumerable<UserAdminResource>>(userAdmins);
            return Ok(userAdminResources);
        }

        /// <summary>
        /// Updates an existing user admin.
        /// </summary>
        [HttpPut("{id}")]
        [SwaggerOperation(
            Summary= "Update a user admin.",
            Description= "Updates an existing user admin."
        )]
        [ProducesResponseType(typeof(UserAdminResource), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(500)]
        public async Task<ActionResult<UserAdminResource>> UpdateUserAdmin(int id, [FromBody] UpdateUserAdminResource resource)
        {
            var command = new UpdateUserAdminCommand(
                id,
                resource.Display,
                resource.Username,
                resource.Email,
                resource.AdminAccess,
                resource.SecurityPin
            );

            try
            {
                var updatedUserAdmin = await _userAdminCommandService.Handle(command);
                var userAdminResource = _mapper.Map<UserAdminResource>(updatedUserAdmin);
                return Ok(userAdminResource);
            }
            catch (ApplicationException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception)
            {
                return StatusCode(500, "An unexpected error occurred while updating the user admin.");
            }
        }
    }
}