namespace PokemonBackend.Models
{
    public class UserPokemon
    {
        public int Id { get; set; }
        public string UserId { get; set; } = default!;
        public int PokemonId { get; set; }
        public string Nickname { get; set; } = "";
        public double Strength { get; set; } 
        public DateTime LastTimeTrained { get; set; } = DateTime.UtcNow;

        public AppUser? User { get; set; }
        public Pokemon? Pokemon { get; set; }
    }
}
