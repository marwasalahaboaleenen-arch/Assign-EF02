using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assign_EF02
{
    public class OrganizerProfileConfig : IEntityTypeConfiguration<OrganizerProfile>
    {
        public void Configure(EntityTypeBuilder<OrganizerProfile> builder)
        {
            builder.ToTable("OrganizerProfiles");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Bio)
                .HasMaxLength(500);

            builder.Property(x => x.WebsiteUrl)
                .HasMaxLength(200);

            builder.Property(x => x.LogoUrl)
                .HasMaxLength(200);
        }

    }
}