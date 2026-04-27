using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assign_EF02
{
  public class AttendeeConfig
    {

        public class AttendeeConfig
        : IEntityTypeConfiguration<Attendee>
        {
            public void Configure(EntityTypeBuilder<Attendee> builder)
            {
                builder.ToTable("Attendees");

                builder.HasKey(x => x.Id);

                builder.Property(x => x.FullName)
                    .IsRequired()
                    .HasMaxLength(150);

                builder.Property(x => x.Email)
                    .IsRequired()
                    .HasMaxLength(150);

                builder.Property(x => x.Street)
                    .IsRequired()
                    .HasMaxLength(200);

                builder.Property(x => x.City)
                    .IsRequired()
                    .HasMaxLength(100);

                builder.Property(x => x.Country)
                    .IsRequired()
                    .HasMaxLength(100);

                builder.Property(x => x.PostalCode)
                    .IsRequired()
                    .HasMaxLength(20);
            }
        }
    }
}
