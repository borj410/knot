using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using System.ComponentModel; 
using System.Linq;
using Swashbuckle.AspNetCore.Annotations;
using System.Net.Mime;
using KnotBackend.users.Domain.Model.Commands;
using KnotBackend.users.Domain.Model.Queries;
using KnotBackend.users.Domain.Services;
using KnotBackend.users.Interfaces.REST.Resources;
using MediatR;
using Microsoft.AspNetCore.Authorization;

namespace KnotBackend.users.Interfaces.REST.Controllers
{
    /// <summary>
    /// REST API controller for user-customer operations.
    /// </summary>
    [ApiController]
    [Route("api/v1/usercustomers")]
    [Produces(MediaTypeNames.Application.Json)] 
    public class UserCustomersController : ControllerBase
    {
        private readonly IUserCustomerCommandService _userCustomerCommandService;
        private readonly IUserCustomerQueryService _userCustomerQueryService;
        private readonly IMapper _mapper;
        private readonly IMediator _mediator;

        /// <summary>
        /// Initializes a new instance of the <see cref="UserCustomersController"/> class.
        /// </summary>
        public UserCustomersController(
            IUserCustomerCommandService userCustomerCommandService,
            IUserCustomerQueryService userCustomerQueryService,
            IMapper mapper,
            IMediator mediator)
        {
            _userCustomerCommandService = userCustomerCommandService;
            _userCustomerQueryService = userCustomerQueryService;
            _mapper = mapper;
            _mediator = mediator;
        }
        
        /// <summary>
        /// Creates a new user customer.
        /// </summary>
        [HttpPost]
        [AllowAnonymous]
        [SwaggerOperation(
            Summary= "Create a user customer.",
            Description= "Creates a new user customer with the default free plan."
            )]
        [ProducesResponseType(typeof(UserCustomerResource), 201)]
        [ProducesResponseType(400)]
        [ProducesResponseType(500)]
        public async Task<ActionResult<UserCustomerResource>> CreateUserCustomer([FromBody] CreateUserCustomerResource resource)
        {
            var command = new RegisterUserCustomerCompositeCommand(
                resource.Username,
                resource.Password,
                resource.Display,
                resource.Email,
                resource.Icon,
                resource.Phrase
            );
            
            try
            {
                var userCustomerResource = await _mediator.Send(command);
                
                return CreatedAtAction(nameof(GetUserCustomerById), new { id = userCustomerResource.Id }, userCustomerResource);
            }
            
           
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }

            catch (KnotBackend.shared.Domain.Exceptions.DuplicateEntityException ex)
            {
                return Conflict(new { message = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new { message = "An unexpected error occurred while creating the user customer." });
            }
        }

        /// <summary>
        /// Returns all user customers.
        /// </summary>
        [AllowAnonymous]
        [HttpGet]
        [SwaggerOperation(
            Summary= "Get all user customers.",
            Description= "Returns all user customers."
            
        )]
        [ProducesResponseType(typeof(IEnumerable<UserCustomerResource>), 200)]
        public async Task<ActionResult<IEnumerable<UserCustomerResource>>> GetAllUserCustomers()
        {
            var query = new GetAllUserCustomerQuery(); 
            var userCustomers = await _userCustomerQueryService.Handle(query);
            var userCustomerResources = _mapper.Map<IEnumerable<UserCustomerResource>>(userCustomers);
            return Ok(userCustomerResources);
        }

        /// <summary>
        /// Returns a user customer by ID.
        /// </summary>
        [AllowAnonymous]
        [HttpGet("{id}")]
        [SwaggerOperation(
            Summary= "Get a user customer by ID.",
            Description= "Returns a user customer by ID."
        )]
        [ProducesResponseType(typeof(UserCustomerResource), 200)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<UserCustomerResource>> GetUserCustomerById(int id)
        {
            var query = new GetUserCustomerByIdQuery(id);
            var userCustomer = await _userCustomerQueryService.Handle(query);
            if (userCustomer == null)
            {
                return NotFound(new { message = $"UserCustomer with ID {id} not found." }); 
            }
            var userCustomerResource = _mapper.Map<UserCustomerResource>(userCustomer);
            return Ok(userCustomerResource);
        }

        /// <summary>
        /// Checks whether the specified user can act as seller.
        /// Returns true for seller customers and admins.
        /// </summary>
        [AllowAnonymous]
        [HttpGet("{id}/has-seller-plan")]
        [SwaggerOperation(
            Summary = "Check seller capability by user ID.",
            Description = "Returns true when user has seller subscription or is an admin."
        )]
        [ProducesResponseType(typeof(object), 200)]
        public async Task<ActionResult<object>> HasSellerPlan(int id)
        {
            var hasSellerPlan = await _userCustomerQueryService.HasSellerPlanAsync(id);
            return Ok(new { hasSellerPlan });
        }

        /// <summary>
        /// Updates an existing user customer.
        /// </summary>
        [Authorize(Roles = "UserCustomer,Admin")]
        [HttpPut("{id}")]
        [SwaggerOperation(
            Summary= "Update a user customer.",
            Description= "Updates an existing user customer."
        )]
        [ProducesResponseType(typeof(UserCustomerResource), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(500)]
        public async Task<ActionResult<UserCustomerResource>> UpdateUserCustomer(int id, [FromBody] UpdateUserCustomerResource resource)
        {
            var command = new UpdateUserCustomerCommand(
                id, 
                resource.Display,
                resource.Email,
                resource.Icon,
                resource.Phrase
                );

            try
            {
                var updatedUserCustomer = await _userCustomerCommandService.Handle(command);
                var userCustomerResource = _mapper.Map<UserCustomerResource>(updatedUserCustomer);
                return Ok(userCustomerResource);
            }
            
            catch (ArgumentException ex) 
            {
                return BadRequest(new { message = ex.Message });
            }
            
            catch (Exception)
            {
                return StatusCode(500, new { message = "An unexpected error occurred while updating the user customer." });
            }
        }
        
        /// <summary>
        /// Updates a user customer's subscription plan.
        /// </summary>
        [Authorize(Roles = "UserCustomer,Admin")]
        [HttpPut("{id}/subscription")]
        [SwaggerOperation(
            Summary = "Update user customer subscription.",
            Description = "Updates the subscription plan for a user customer."
        )]
        [ProducesResponseType(typeof(UserCustomerResource), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public async Task<ActionResult<UserCustomerResource>> UpdateUserCustomerSubscription(int id, [FromBody] UpdateUserCustomerSubscriptionResource resource)
        {
            var command = new UpdateUserCustomerSubscriptionCommand(id, resource.NewSubscriptionPlan);
            try
            {
                var userCustomer = await _userCustomerCommandService.Handle(command);
                
                if (userCustomer == null) 
                {
                    return NotFound(new { message = $"UserCustomer with ID {id} not found." });
                }
                var userCustomerResource = _mapper.Map<UserCustomerResource>(userCustomer);
                return Ok(userCustomerResource);
            }
            catch (ArgumentException ex) 
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception) 
            {
                return StatusCode(500, new { message = "An unexpected error occurred while updating the user customer subscription." });
            }
        }

        /// <summary>
        /// Deletes a user customer.
        /// </summary>
        [Authorize(Roles = "UserCustomer,Admin")]
        [HttpDelete("{id}")]
        [SwaggerOperation(
            Summary= "Delete a user customer.",
            Description= "Deletes a user customer."
        )]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> DeleteUserCustomer(int id)
        {
            var command = new DeleteUserCustomerCommand(id);
            try
            {
                bool removed = await _userCustomerCommandService.Handle(command); 
                if (!removed)
                {
                    return NotFound(new { message = $"UserCustomer with ID {id} not found." });
                }
                return NoContent();
            }
            
            catch (ArgumentException ex) 
            {
                
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new { message = "An unexpected error occurred while deleting the user customer." });
            }
        }
    }
}