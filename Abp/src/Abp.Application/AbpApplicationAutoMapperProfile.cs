using Abp.CustomerOrders;
using Abp.CustomerOrders.Dtos;
using AutoMapper;
using System;

namespace Abp;

public class AbpApplicationAutoMapperProfile : Profile
{
    public AbpApplicationAutoMapperProfile()
    {
        /* You can configure your AutoMapper mapping configuration here.
         * Alternatively, you can split your mapping configurations
         * into multiple profile classes for a better organization. */
        CreateMap<Customer, CustomerDto>()
                .ForMember(dest => dest.OrderCount, opt => opt.Ignore())
                .ForMember(dest => dest.TotalOrderValue, opt => opt.Ignore());

        CreateMap<Customer, CustomerWithOrdersDto>()
            .ForMember(dest => dest.OrderCount, opt => opt.Ignore())
            .ForMember(dest => dest.TotalOrderValue, opt => opt.Ignore())
            .ForMember(dest => dest.Orders, opt => opt.Ignore());

        CreateMap<CreateUpdateCustomerDto, Customer>()
            .ConstructUsing((src, ctx) =>
                new Customer(ctx.Items["Id"] as Guid? ?? Guid.NewGuid(), src.Name, src.Email, src.Address));

        CreateMap<Order, OrderDto>()
            .ForMember(dest => dest.CustomerName, opt => opt.Ignore());

        CreateMap<CreateOrderDto, Order>()
            .ConstructUsing((src, ctx) =>
                new Order(ctx.Items["Id"] as Guid? ?? Guid.NewGuid(), src.CustomerId, src.OrderNumber, src.ProductName, src.Quantity, src.UnitPrice));
    }
}
