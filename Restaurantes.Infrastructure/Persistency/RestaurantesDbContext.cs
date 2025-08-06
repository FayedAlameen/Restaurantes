using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Restaurantes.Domain.Entities;


namespace Restaurantes.Infrastructure.Persistency
{
    internal class RestaurantesDbContext(DbContextOptions<RestaurantesDbContext> options) 
        : IdentityDbContext<User>(options)
    {
        internal DbSet<Restaurante> Restaurantes { get; set; }
        internal DbSet<Dish> dishes { get; set; }
        //internal DbSet<Address> addresses { get; set; }

        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Restaurante>()
                .OwnsOne(r => r.address);
            modelBuilder.Entity<Restaurante>()
                .HasMany(r => r.Dishes)
                .WithOne()
                .HasForeignKey(d => d.RestauranteID);
        }
    }
    
}
