using AutoMapper;
using KnotBackend.commerce.Domain.Model.Aggregates;
using KnotBackend.commerce.Domain.Model.Commands;
using KnotBackend.commerce.Domain.Model.Entities;
using KnotBackend.commerce.Domain.Model.ValueObjects;
using KnotBackend.commerce.Interfaces.REST.Resources;

namespace KnotBackend.commerce.Interfaces.REST.Transform
{
    public class CommerceMappingProfile : Profile
    {
        public CommerceMappingProfile()
        {
            CreateMap<Product, ProductResource>();
            CreateMap<CartItem, CartItemResource>();
            CreateMap<OrderItem, OrderItemResource>();
            CreateMap<Shipping, ShippingResource>();
            CreateMap<Order, OrderResource>();
            CreateMap<Review, ReviewResource>();
            CreateMap<Recommendation, RecommendationResource>();

            CreateMap<CreateCartItemResource, CreateCartItemCommand>();
            CreateMap<CreateOrderResource, CreateOrderCommand>();
            CreateMap<ShippingResource, Shipping>();
            CreateMap<CreateReviewResource, CreateReviewCommand>();
        }
    }
}
