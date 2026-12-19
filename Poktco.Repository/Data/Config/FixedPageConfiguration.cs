using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Poktco.Core.Models.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Poktco.Repository.Data.Config
{
    public class FixedPageConfiguration : IEntityTypeConfiguration<FixedPage>
    {
        public void Configure(EntityTypeBuilder<FixedPage> builder)
        {
            builder.ToTable("FixedPages");

            builder.HasKey(fp => fp.Id);

            builder.Property(fp => fp.Title)
                   .IsRequired()
                   .HasMaxLength(150);

            builder.Property(fp => fp.Content)
                   .HasColumnType("nvarchar(max)");
        }
    }
}
