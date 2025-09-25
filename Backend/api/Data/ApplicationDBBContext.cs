using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace api.Data
{
    public class ApplicationDBBContext : IdentityDbContext<Users>
    {
        public ApplicationDBBContext(DbContextOptions dbContextOptions) : base(dbContextOptions)
        {

        }

        public DbSet<Books> Books { get; set; }
        public DbSet<Borrows> Borrows { get; set; }
        public DbSet<Reviews> Reviews { get; set; }
        

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Borrows>(x=> x.HasKey(p=> new{p.UsersId, p.BookID}));

            builder.Entity<Borrows>()
                .HasOne(u=> u.Users)
                .WithMany(u=> u.Borrow)
                .HasForeignKey(p => p.UsersId);

            builder.Entity<Borrows>()
                .HasOne(u=> u.Books)
                .WithMany(u=> u.Borrow)
                .HasForeignKey(p => p.BookID);

            List<IdentityRole> roles = new List<IdentityRole>
{
    new IdentityRole
    {
        Id = "1", 
        Name = "Admin",
        NormalizedName = "ADMIN",
        ConcurrencyStamp = "1" 
    },
    new IdentityRole
    {
        Id = "2",
        Name = "User",
        NormalizedName = "USER",
        ConcurrencyStamp = "2"
    }
};

            builder.Entity<IdentityRole>().HasData(roles);

        }
    }
}