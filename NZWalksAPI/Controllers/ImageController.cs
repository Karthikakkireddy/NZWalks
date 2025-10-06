using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using NZWalksAPI.Models.Domains;
using NZWalksAPI.Models.DTOs;
using NZWalksAPI.Repositories;

namespace NZWalksAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ImageController : ControllerBase
    {

       

        private readonly IMapper mapper;
        private readonly IImageRepository imageRepository;

        public ImageController(IMapper mapper, IImageRepository imageRepository)
        {
            this.mapper = mapper;
            this.imageRepository = imageRepository;
        }
        [HttpPost("Upload")]
        public async Task<IActionResult> Upload([FromForm] ImageRequestDto imageDto)
        {
            ValidateFileUpload(imageDto);
            if (ModelState.IsValid) 
            {
                var imageDomainModel = mapper.Map<ImageModel>(imageDto);

                await imageRepository.Upload(imageDomainModel);

                return Ok(imageDomainModel);
            }

            return BadRequest(ModelState);

        }
        private void ValidateFileUpload(ImageRequestDto imageRequestDto) 
        {
            var allowedExtensions = new string[]
            {
                ".jpg",
                ".jpeg",
                ".png"
            };

            if (allowedExtensions.Contains(Path.GetExtension(imageRequestDto.ImageFile.FileName)))
            {
                ModelState.AddModelError("file", "The file type is not supported");
            }

            if(imageRequestDto.ImageFile.Length > 10485760)
            {
                ModelState.AddModelError("size", "The size exceeded the limit   ");
            }
        }
    }
}
