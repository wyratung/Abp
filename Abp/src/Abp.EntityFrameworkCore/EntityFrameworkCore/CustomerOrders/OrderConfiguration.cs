using Abp.CustomerOrders;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.EntityFrameworkCore.Modeling;

namespace Abp.EntityFrameworkCore.CustomerOrders
{
    public class OrderConfiguration : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.ToTable(AbpConsts.DbTablePrefix + "Orders", AbpConsts.DbSchema);

            builder.ConfigureByConvention();

            builder.Property(x => x.OrderNumber)
                .IsRequired()
                .HasMaxLength(CustomerOrdersConsts.MaxOrderNumberLength);

            builder.Property(x => x.ProductName)
                .IsRequired()
                .HasMaxLength(CustomerOrdersConsts.MaxProductNameLength);

            builder.Property(x => x.UnitPrice)
                .HasColumnType("decimal(18,2)");

            builder.Property(x => x.TotalAmount)
                .HasColumnType("decimal(18,2)");

            builder.HasIndex(x => x.OrderNumber).IsUnique();
            builder.HasIndex(x => x.CustomerId);
            builder.HasIndex(x => x.Status);
            builder.HasIndex(x => x.OrderDate);

            // Association - Foreign Key only
            builder.HasOne<Customer>()
                .WithMany()
                .HasForeignKey(x => x.CustomerId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
