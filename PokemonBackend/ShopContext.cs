using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PokemonBackend.Models;

namespace PokemonBackend
{
    public class ShopContext : IdentityDbContext<AppUser>
    {
        public ShopContext(DbContextOptions<ShopContext> options) : base(options) { }

        public DbSet<Pokemon> Pokemon => Set<Pokemon>();
        public DbSet<UserPokemon> UserPokemon => Set<UserPokemon>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<UserPokemon>()
                .HasOne(up => up.User)
                .WithMany()
                .HasForeignKey(up => up.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<UserPokemon>()
                .HasOne(up => up.Pokemon)
                .WithMany()
                .HasForeignKey(up => up.PokemonId)
                .OnDelete(DeleteBehavior.Cascade);


            builder.Entity<Pokemon>().HasData(
                new Pokemon { Id = 1, Name = "Pikachu", Type = "Electric", ImageUrl = "/images/pikachu.png" },
                new Pokemon { Id = 2, Name = "Charmander", Type = "Fire", ImageUrl = "/images/charmander.png" },
                new Pokemon { Id = 3, Name = "Squirtle", Type = "Water",  ImageUrl = "/images/squirtle.png" }
            );
        }
    }
}
