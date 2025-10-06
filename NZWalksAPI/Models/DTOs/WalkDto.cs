using NZWalksAPI.Models.Domains;

namespace NZWalksAPI.Models.DTOs
{
    public class WalkDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public double LengthInKm { get; set; }
        public string? WalkImageURL { get; set; }

       
        public DifficultyDto Difficulty { get; set; }
        public RegionDTO Region { get; set; }
       
    }
}
