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
    public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
    {
        public void Configure(EntityTypeBuilder<Customer> builder)
        {
            builder.ToTable(AbpConsts.DbTablePrefix + "Customers", AbpConsts.DbSchema);

            builder.ConfigureByConvention();

            builder.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(CustomerOrdersConsts.MaxNameLength);

            builder.Property(x => x.Email)
                .IsRequired()
                .HasMaxLength(CustomerOrdersConsts.MaxEmailLength);

            builder.Property(x => x.Address)
                .HasMaxLength(CustomerOrdersConsts.MaxAddressLength);

            builder.HasIndex(x => x.Email).IsUnique();

            
        }
    }
}
