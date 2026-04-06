using AutoMapper;
using KnotBackend.forums.Domain.Model.Aggregates;
using KnotBackend.forums.Domain.Model.Commands;
using KnotBackend.forums.Interfaces.REST.Resources;

namespace KnotBackend.forums.Interfaces.REST.Transform
{
    /// <summary>
    /// AutoMapper profile for the forums module.
    /// </summary>
    public class ForumsMappingProfile : Profile
    {
        /// <summary>
        /// Initializes mapping configuration for forums resources, commands, and aggregates.
        /// </summary>
        public ForumsMappingProfile()
        {
            CreateMap<CreateForumResource, CreateForumCommand>();
            CreateMap<CreatePostResource, CreatePostCommand>();

            
            CreateMap<Forum, ForumResource>();
            CreateMap<Post, PostResource>();
            
            CreateMap<PostReaction, PostReactionResource>();
            
            CreateMap<Comment, CommentResource>();
            
            CreateMap<JoinForumResource, JoinForumCommand>();
            CreateMap<UserForum, UserForumResource>();
        }
    }
}