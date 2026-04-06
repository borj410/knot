using System.Collections.Generic;
using System.Threading.Tasks;
using KnotBackend.forums.Domain.Model.Aggregates;
using KnotBackend.forums.Domain.Model.Queries;
using KnotBackend.forums.Domain.Repositories;
using KnotBackend.forums.Domain.Services;
using KnotBackend.users.Interfaces.ACL;

namespace KnotBackend.forums.Application.Internal.QueryServices
{
    public class ForumQueryService : IForumQueryService
    {
        private readonly IForumRepository _forumRepository;
        private readonly IUserForumRepository _userForumRepository;
        private readonly IUserCustomerContextFacade _userCustomerContextFacade;
        private readonly IUserAdminContextFacade _userAdminContextFacade;

        public ForumQueryService(
            IForumRepository forumRepository,
            IUserForumRepository userForumRepository,
            IUserCustomerContextFacade userCustomerContextFacade,
            IUserAdminContextFacade userAdminContextFacade)
        {
            _forumRepository = forumRepository;
            _userForumRepository = userForumRepository;
            _userCustomerContextFacade = userCustomerContextFacade;
            _userAdminContextFacade = userAdminContextFacade;
        }

        public async Task<IEnumerable<Forum>> Handle(GetAllForumsQuery query)
        {
            return await _forumRepository.ListAsync();
        }

        public async Task<Forum> Handle(GetForumByIdQuery query)
        {
            return await _forumRepository.GetByIdAsync(query.ForumId);
        }
        
        public async Task<bool> Handle(CheckUserJoinedQuery query)
        {
            var userForum = await _userForumRepository
                .GetByUserAndForumIdsAsync(query.UserCustomerId, query.ForumId);

            return userForum != null;
        }
        
        public async Task<bool> Handle(CheckUserOwnerQuery query)
        {
            var forum = await _forumRepository.GetByIdAsync(query.ForumId);
            
            if (forum == null)
            {
                return false;
            }
            
            return forum.OwnerId == query.UserCustomerId;
        }
        
        public async Task<ForumMembersDetailsResult> Handle(GetForumMembersQuery query)
        {
            var forum = await _forumRepository.GetByIdWithMembersAsync(query.ForumId); 
            
            if (forum == null)
            {
                return null; 
            }
            
            var memberIds = forum.UserForums
                .Select(uc => uc.UserCustomerId)
                .Where(userId => userId != forum.OwnerId)
                .ToList();
            
            var memberResources = new List<ForumMemberSummaryResult>();
            ForumMemberSummaryResult ownerResource = null;
            
            var ownerCustomer = await _userCustomerContextFacade.GetUserCustomerProfileById(forum.OwnerId);
            var ownerAdmin = ownerCustomer == null
                ? await _userAdminContextFacade.GetUserAdminProfileById(forum.OwnerId)
                : null;

            if (ownerCustomer != null)
            {
                ownerResource = new ForumMemberSummaryResult(ownerCustomer.Id, ownerCustomer.Username, ownerCustomer.Icon);
            }
            else if (ownerAdmin != null)
            {
                ownerResource = new ForumMemberSummaryResult(ownerAdmin.Id, ownerAdmin.Username, ownerAdmin.Icon);
            }
            
            else 
            {
                 throw new InvalidOperationException($"Owner with ID {forum.OwnerId} for forum {forum.Id} not found.");
            }
            
            foreach (var userId in memberIds)
            {
                var userCustomer = await _userCustomerContextFacade.GetUserCustomerProfileById(userId);

                if (userCustomer != null)
                {
                    var userResource = new ForumMemberSummaryResult(
                        userCustomer.Id,
                        userCustomer.Username, 
                        userCustomer.Icon      
                    );
                    memberResources.Add(userResource);
                    continue;
                }

                var userAdmin = await _userAdminContextFacade.GetUserAdminProfileById(userId);
                if (userAdmin != null)
                {
                    var userResource = new ForumMemberSummaryResult(
                        userAdmin.Id,
                        userAdmin.Username,
                        userAdmin.Icon
                    );
                    memberResources.Add(userResource);
                }
            }
            
            return new ForumMembersDetailsResult(
                forum.Id,
                ownerResource,
                memberResources
            );
        }
        
        public async Task<IEnumerable<Forum>> GetForumsByOwnerIdAsync(int ownerId)
        {
            return await _forumRepository.GetForumsByOwnerIdAsync(ownerId);
        }
    }
}
