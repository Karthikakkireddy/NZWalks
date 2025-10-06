using NZWalksAPI.Models.Domains;

namespace NZWalksAPI.Repositories
{
    public interface IRegionRepository
    {
        Task<List<Region>> getAllAsync();
        Task<Region?> getByIdAsync(Guid id);

        Task<Region> createRegionAsync(Region region);

        Task<Region?> updateRegionAsync(Guid id, Region region);

        Task<Region?> deleteRegionAsync(Guid id);
    }
}
