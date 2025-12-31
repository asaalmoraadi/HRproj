//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.EntityFrameworkCore.Metadata.Builders;

//namespace Data.Configurations
//{
    

//    public class UserConfiguration : IEntityTypeConfiguration <user>
//    {
//        public void Configure(EntityTypeBuilder<User> builder)
//        {
//            builder.ToTable("Users");

//            builder.HasKey(x => x.Id);

//            builder.Property(x => x.EmployeeCode)
//                   .HasMaxLength(20)
//                   .IsUnicode(false)
//                   .IsRequired();
//        }
//    }
//}
