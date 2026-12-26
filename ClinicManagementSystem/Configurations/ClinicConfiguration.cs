using ClinicManagementSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClinicManagementSystem.Configurations
{
    public class ClinicConfiguration : IEntityTypeConfiguration<Clinic>
    {
        public void Configure(EntityTypeBuilder<Clinic> builder)
        {
            builder.Property(C => C.Name).HasMaxLength(100).IsRequired(true);
            builder.HasIndex(C => C.Name).IsUnique();
            builder.Property(C => C.Specialty).HasMaxLength(100).IsRequired(true);
            builder.Property(C => C.Location).HasMaxLength(200).IsRequired(true);
            builder.Property(C => C.Phone).HasMaxLength(20).IsRequired(true);
        }
    }
}
