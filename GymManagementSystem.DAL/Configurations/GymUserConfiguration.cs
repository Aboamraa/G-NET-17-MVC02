using GymManagementSystem.DAL.Models.Abstracts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementSystem.DAL.Configurations
{
    public class GymUserConfiguration<T> : IEntityTypeConfiguration<T> where T : GymUser
    {
        public void Configure(EntityTypeBuilder<T> builder)
        {
            builder.Property(gu => gu.Name).HasColumnType("varchar(50)");
            builder.Property(gu => gu.Email).HasColumnType("varchar(100)");
            builder.Property(gu => gu.PhoneNumber).HasColumnType("varchar(11)");

            builder.OwnsOne(gu => gu.Address, a =>
            {
                a.Property(a => a.Street).HasColumnType("varchar(30)").HasColumnName("Street");
                a.Property(a => a.City).HasColumnType("varchar(30)").HasColumnName("City");
                a.Property(a => a.BuildingNumber).HasColumnName("BuildingNumber");
            });

            builder.HasIndex(gu => gu.Email).IsUnique();
            builder.HasIndex(gu => gu.PhoneNumber).IsUnique();


            builder.ToTable(tb => tb.HasCheckConstraint("CK_Email_Format", "Email LIKE '_%@_%._%'"));
            builder.ToTable(tb => tb.HasCheckConstraint("CK_PhoneNumber_Format", "PhoneNumber LIKE '011%' or PhoneNumber LIKE '012%' or PhoneNumber LIKE '010%' or PhoneNumber LIKE '015%'"));

        }
    }
}
