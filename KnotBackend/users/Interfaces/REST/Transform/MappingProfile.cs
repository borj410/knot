using AutoMapper;
using KnotBackend.users.Domain.Model.Aggregates;
using KnotBackend.users.Domain.Model.Commands;
using KnotBackend.users.Interfaces.REST.Resources;

namespace KnotBackend.users.Interfaces.REST.Transform
{
    /// <summary>
    /// AutoMapper profile for the users module.
    /// </summary>
    public class UsersMappingProfile : Profile
    {
        /// <summary>
        /// Initializes mapping configuration for users resources, commands, and aggregates.
        /// </summary>
        public UsersMappingProfile()
        {
            CreateMap<CreateUserCustomerResource, CreateUserCustomerCommand>();
            CreateMap<UserCustomer, UserCustomerResource>();
            CreateMap<UpdateUserCustomerResource, UpdateUserCustomerCommand>();
            CreateMap<UserAdmin, UserAdminResource>();
            CreateMap<UpdateUserAdminResource, UpdateUserAdminCommand>();
            CreateMap<User, UserResource>();
            CreateMap<RegisterUserCustomerRequest, RegisterUserCustomerCompositeCommand>();
        }
    }
}