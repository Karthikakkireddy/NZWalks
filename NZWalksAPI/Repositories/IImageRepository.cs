using NZWalksAPI.Models.Domains;

namespace NZWalksAPI.Repositories
{
    public interface IImageRepository
    {
       Task<ImageModel> Upload(ImageModel image);
    }
}
