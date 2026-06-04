using GymManagementSystem.DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementSystem.DAL.Configurations
{
    public class SessionConfiguration : IEntityTypeConfiguration<Session>
    {
        public void Configure(EntityTypeBuilder<Session> builder)
        {
            builder.Property(s => s.Capacity)
                   .HasColumnType("int");

            builder.ToTable(t => t.HasCheckConstraint("CK_Session_Capacity", "Capacity >= 1 and Capacity <= 25"));

            builder.ToTable(
                t =>
                {
                    t.HasCheckConstraint("CK_Session_Time", "StartTime < EndTime");
                    t.HasCheckConstraint("CK_Session_Capacity", "Capacity Between 1 and 25");
                });
        }
    }
}
