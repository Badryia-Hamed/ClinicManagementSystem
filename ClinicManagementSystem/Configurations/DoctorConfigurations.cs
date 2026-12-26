using ClinicManagementSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClinicManagementSystem.Configurations
{
    public class DoctorConfigurations : IEntityTypeConfiguration<Doctor>
    {
        public void Configure(EntityTypeBuilder<Doctor> builder)
        {
            builder.Property(D => D.FullName).IsRequired(true).HasMaxLength(100);
            builder.Property(D => D.Phone).IsRequired(true).HasMaxLength(20);
            builder.HasIndex(D => D.Phone).IsUnique();
            builder.Property(D => D.Email).IsRequired(true).HasMaxLength(100);
            builder.HasIndex(D => D.Email).IsUnique();
            builder.Property(D => D.Title).HasConversion<string>();

            builder.HasOne(D => D.clinic).WithMany(C => C.Doctors).HasForeignKey(D => D.clinicId).OnDelete(DeleteBehavior.Restrict);
                  
        }
    }
}
