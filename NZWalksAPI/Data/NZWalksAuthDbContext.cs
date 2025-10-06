using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace NZWalksAPI.Data
{
    public class NZWalksAuthDbContext : IdentityDbContext
    {
        public NZWalksAuthDbContext(DbContextOptions<NZWalksAuthDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            var readerRolerId = "e3a3e5e6-2e70-49c3-87a2-b6cefee5d879";
            var writerRoleId = "fbca263c-d16f-4ad7-a67e-bf483cae400a";
            var roles = new List<IdentityRole>
            {
                 new IdentityRole
                    {
                        Id = readerRolerId,
                        ConcurrencyStamp = readerRolerId,
                        Name = "Reader",
                        NormalizedName = "Reader".ToUpper()
                    },
                    new IdentityRole
                    {
                        Id = writerRoleId,
                        ConcurrencyStamp = writerRoleId,
                        Name = "Writer",
                        NormalizedName = "Writer".ToUpper()
                    }

            };

            builder.Entity<IdentityRole>().HasData(roles);
                   
               

        }
       
    }
}
