using AutoMapper;
using GadgetHub.Api.Models;
using GadgetHub.Api.DTOs;

namespace GadgetHub.Api.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // User/Authentication mappings
            CreateMap<User, UserResponse>();
            CreateMap<RegisterRequest, User>()
                .ForMember(dest => dest.UserId, opt => opt.Ignore())
                .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.Name))
                .ForMember(dest => dest.PhoneNumber, opt => opt.MapFrom(src => src.Phone))
                .ForMember(dest => dest.PasswordHash, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.LastLoginAt, opt => opt.Ignore())
                .ForMember(dest => dest.IsActive, opt => opt.Ignore())
                .ForMember(dest => dest.Orders, opt => opt.Ignore());
            
            // Product mappings
            CreateMap<Product, ProductResponse>()
                .ForMember(dest => dest.ProductId, opt => opt.MapFrom(src => src.ProductId));
            
            // Order mappings
            CreateMap<CreateOrderRequest, Order>()
                .ForMember(dest => dest.OrderId, opt => opt.Ignore())
                .ForMember(dest => dest.OrderDate, opt => opt.Ignore())
                .ForMember(dest => dest.Status, opt => opt.Ignore())
                .ForMember(dest => dest.TotalAmount, opt => opt.Ignore())
                .ForMember(dest => dest.OrderItems, opt => opt.MapFrom(src => src.OrderItems));
                
            CreateMap<Order, OrderResponse>();
            
            // OrderItem mappings
            CreateMap<OrderItemRequest, OrderItem>()
                .ForMember(dest => dest.OrderItemId, opt => opt.Ignore())
                .ForMember(dest => dest.OrderId, opt => opt.Ignore())
                .ForMember(dest => dest.TotalPrice, opt => opt.MapFrom(src => src.Quantity * src.UnitPrice))
                .ForMember(dest => dest.Order, opt => opt.Ignore());
                
            CreateMap<OrderItem, OrderItemResponse>();
            
            // Quotation mappings
            CreateMap<Quotation, QuotationResponse>();
            CreateMap<QuotationItem, QuotationItemResponse>();
            
            // Distributor response mappings
            CreateMap<DistributorQuotationResponse, Quotation>()
                .ForMember(dest => dest.QuotationId, opt => opt.Ignore())
                .ForMember(dest => dest.Order, opt => opt.Ignore())
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => QuotationStatus.Received))
                .ForMember(dest => dest.QuotationItems, opt => opt.MapFrom(src => src.Items));
                
            CreateMap<DistributorQuotationItem, QuotationItem>()
                .ForMember(dest => dest.QuotationItemId, opt => opt.Ignore())
                .ForMember(dest => dest.QuotationId, opt => opt.Ignore())
                .ForMember(dest => dest.Quotation, opt => opt.Ignore());
        }
    }
}
