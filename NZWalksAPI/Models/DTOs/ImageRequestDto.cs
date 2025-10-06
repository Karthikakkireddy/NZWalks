using System.ComponentModel.DataAnnotations;

namespace NZWalksAPI.Models.DTOs
{
    public class ImageRequestDto
    {
        [Required]
        public IFormFile ImageFile { get; set; }
        [Required]
        public string FileName { get; set; }
        public string? FileDescription { get; set; }
       
    }
}
