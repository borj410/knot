using System;
using System.Threading;
using System.Threading.Tasks;
using KnotBackend.users.Domain.Model.Aggregates;
using KnotBackend.users.Domain.Model.Commands;
using KnotBackend.users.Domain.Repositories;
using MediatR;
using KnotBackend.shared.Domain.Repositories;
using KnotBackend.IAM.Domain.Model.Commands;
using KnotBackend.IAM.Application.Resources;
using KnotBackend.users.Domain.Model.ValueObjects;
using KnotBackend.notifications.Domain.Model.Commands;
using KnotBackend.notifications.Domain.Model.ValueObjects;
using KnotBackend.notifications.Domain.Services;

namespace KnotBackend.users.Application.Internal.CommandServices
{
    public class RegisterUserCustomerCompositeCommandHandler : IRequestHandler<RegisterUserCustomerCompositeCommand, UserCustomer>
    {
        private readonly IUserCustomerRepository _userCustomerRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMediator _mediator;
        private readonly INotificationCommandService _notificationCommandService;

        public RegisterUserCustomerCompositeCommandHandler(
            IUserCustomerRepository userCustomerRepository,
            IUnitOfWork unitOfWork,
            IMediator mediator,
            INotificationCommandService notificationCommandService)
        {
            _userCustomerRepository = userCustomerRepository;
            _unitOfWork = unitOfWork;
            _mediator = mediator;
            _notificationCommandService = notificationCommandService;
        }

        public async Task<UserCustomer> Handle(RegisterUserCustomerCompositeCommand command, CancellationToken cancellationToken)
        {
            var userCustomer = new UserCustomer(
                command.Display,
                command.Username,
                command.Email,
                command.Icon,
                command.Phrase,
                SubscriptionPlan.basic
            );
            
            await _userCustomerRepository.AddAsync(userCustomer);
            
            await _unitOfWork.CompleteAsync();
            
            if (userCustomer.Id == 0)
            {
                throw new ApplicationException("Failed to generate UserCustomer ID during registration.");
            }
            
            var registerIamCommand = new RegisterCommand(
                userCustomer.Id,
                command.Username,
                command.Password
            );
            
            await _mediator.Send(registerIamCommand, cancellationToken);

            await _notificationCommandService.Handle(new CreateNotificationCommand(
                userCustomer.Id,
                ENotificationType.Welcome,
                DateTime.UtcNow,
                "Welcome to Knot",
                $"Hi {userCustomer.Display}, welcome to Knot! We are happy to have you here."
            ));
        
            return userCustomer;
        }
    }
}
