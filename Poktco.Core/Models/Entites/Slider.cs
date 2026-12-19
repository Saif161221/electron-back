namespace Poktco.Core.Models.Entites
{
    public class Slider
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public ICollection<Image> Images { get; set; } = new List<Image>();
    }
}