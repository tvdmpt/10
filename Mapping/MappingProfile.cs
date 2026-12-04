using AutoMapper;
using _8_практическая_работа.Dto;
using _8_практическая_работа.Models;
using _8_практическая_работа.Helpers;
namespace _8_практическая_работа.Mapping;
public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Product,ProductDto>().ForMember(d=>d.CategoryName,o=>o.MapFrom(s=>s.Category.Name));
        CreateMap<Product,ProductSummaryDto>();
        CreateMap<CreateProductDto,Product>();
        CreateMap<UpdateProductDto,Product>();
        CreateMap<PatchProductDto,Product>().ForAllMembers(o=>o.Condition((src,dest,srcMember)=>srcMember!=null));

        CreateMap<Category,CategoryDto>();
        CreateMap<CreateCategoryDto,Category>();
        CreateMap<UpdateCategoryDto,Category>();
        CreateMap<PatchCategoryDto,Category>().ForAllMembers(o=>o.Condition((src,dest,srcMember)=>srcMember!=null));

        CreateMap<Order,OrderDto>().ForMember(d=>d.UserName,o=>o.MapFrom(s=>s.User.Name))
            .ForMember(d=>d.Items,o=>o.MapFrom(s=>s.OrderItems));
        CreateMap<CreateOrderDto,Order>();
        CreateMap<UpdateOrderDto,Order>();
        CreateMap<PatchOrderDto,Order>().ForAllMembers(o=>o.Condition((src,dest,srcMember)=>srcMember!=null));

        CreateMap<CartItem,CartItemDto>().ForMember(d=>d.ProductName,o=>o.MapFrom(s=>s.Product.Name))
            .ForMember(d=>d.ProductPrice,o=>o.MapFrom(s=>s.Product.Price));
        CreateMap<CreateCartItemDto,CartItem>(); CreateMap<UpdateCartItemDto,CartItem>();
        CreateMap<PatchCartItemDto,CartItem>().ForAllMembers(o=>o.Condition((src,dest,srcMember)=>srcMember!=null));

        CreateMap<OrderItem,OrderItemDto>().ForMember(d=>d.ProductName,o=>o.MapFrom(s=>s.Product.Name))
            .ForMember(d=>d.TotalPrice,o=>o.MapFrom(s=>s.Quantity*s.UnitPrice));
        CreateMap<CreateOrderItemDto,OrderItem>(); CreateMap<UpdateOrderItemDto,OrderItem>();
        CreateMap<PatchOrderItemDto,OrderItem>().ForAllMembers(o=>o.Condition((src,dest,srcMember)=>srcMember!=null));

        CreateMap<User,UserDto>();
        CreateMap<CreateUserDto,User>().ForMember(d=>d.PasswordHash,o=>o.Ignore()).ForMember(d=>d.Salt,o=>o.Ignore())
            .AfterMap((s,d)=>{ d.PasswordHash=PasswordHasher.Hash(s.Password,out var salt); d.Salt=salt; });
        CreateMap<UpdateUserDto,User>().ForMember(d=>d.PasswordHash,o=>o.Ignore()).ForMember(d=>d.Salt,o=>o.Ignore())
            .AfterMap((s,d)=>{ if(!string.IsNullOrWhiteSpace(s.Password)){d.PasswordHash=PasswordHasher.Hash(s.Password,out var salt);d.Salt=salt;} });
        var patchUserMap = CreateMap<PatchUserDto, User>();

        patchUserMap.ForAllMembers(o =>
            o.Condition((src, dest, srcMember) => srcMember != null));

        patchUserMap.AfterMap((s, d) =>
        {
            if (!string.IsNullOrWhiteSpace(s.Password))
            {
                d.PasswordHash = PasswordHasher.Hash(s.Password, out var salt);
                d.Salt = salt;
            }
        });
    }
}
