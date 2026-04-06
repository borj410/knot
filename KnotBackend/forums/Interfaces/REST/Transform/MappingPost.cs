using AutoMapper;
using KnotBackend.forums.Domain.Model.Aggregates;
using KnotBackend.forums.Domain.Model.Commands;
using KnotBackend.forums.Interfaces.REST.Resources;

namespace KnotBackend.forums.Interfaces.REST.Transform
{
    public class MappingPost : Profile
    {
        public MappingPost()
        {
            
            CreateMap<CreatePostResource, CreatePostCommand>();

            
            CreateMap<Post, PostResource>();
        }
    }
}