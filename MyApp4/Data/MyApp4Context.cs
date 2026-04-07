using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MyApp4.Dtos;
using MyApp4.Models;

namespace MyApp4.Data
{
    public class MyApp4Context : IdentityDbContext<Users>
    {

        public MyApp4Context(DbContextOptions<MyApp4Context> option) : base(option) { }


        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) 
        {

            optionsBuilder.UseSqlServer("Data Source=DESKTOP-EPS5OP9;Initial Catalog=MyApp4_database;Integrated Security=True;Pooling=False;Encrypt=False;Trust Server Certificate=True");



            base.OnConfiguring(optionsBuilder);
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder) {

            modelBuilder.Entity<Category>().HasData(
                   
                          new Category { Id = 1, Name = "friut" },
                          new Category { Id = 2, Name = "Drink" }
                         
                );

            //modelBuilder.Entity<Item>().HasQueryFilter(i => i.CategoryId != 2);



            modelBuilder.Entity<Category>().HasMany(c => c.Items)
                                       .WithOne(i => i.Category)
                                       .HasForeignKey(i => i.CategoryId)
                                       .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Attachment>().HasOne(m => m.item)
                                            .WithMany(i => i.Attachments)
                                            .HasForeignKey(m => m.ItemId);


            base.OnModelCreating(modelBuilder);

        }

       
    public DbSet<Item> Items { get; set; }
    public DbSet<Category> Categories { get; set;  }


    public DbSet<Attachment> Attachments { get; set; }  

 


    }

    
}
