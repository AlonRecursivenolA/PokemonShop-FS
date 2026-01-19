namespace PokemonBackend.Models
{
    public class Pokemon
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        public string Type { get; set; } = default!;
        public int Strength { get; set; } = 10;
        public string ImageUrl { get; set; } = "";
    }
}
