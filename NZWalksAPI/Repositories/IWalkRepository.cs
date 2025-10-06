using NZWalksAPI.Models.Domains;

namespace NZWalksAPI.Repositories
{
    public interface IWalkRepository
    {
        Task<Walk> addWalkAsync(Walk walk);
        Task<List<Walk>> listWalksAsync(
            string? filterOn = null , string? filterQuery = null,
            string? sortBy = null, string? sortOrder = "asc", 
            int currentPage = 1 , int pageSize = 4);
        Task<Walk?> getWalkById(Guid id);
        Task<Walk?> updateWalkAsync(Guid id,Walk walk);
        Task<Walk?> deleteWalkAsync(Guid id);
    }
}
