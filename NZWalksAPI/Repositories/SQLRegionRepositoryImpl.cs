using Microsoft.EntityFrameworkCore;
using NZWalksAPI.Data;
using NZWalksAPI.Models.Domains;

namespace NZWalksAPI.Repositories
{
    public class SQLRegionRepositoryImpl : IRegionRepository
    {
        private readonly NZWalksDbContext dbContext;

        public SQLRegionRepositoryImpl(NZWalksDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<List<Region>> getAllAsync()
        {
            return await dbContext.Regions.ToListAsync();
        }

        public async Task<Region?> getByIdAsync(Guid id)
        {
            return await dbContext.Regions.FindAsync(id);
        }
      

        public async Task<Region> createRegionAsync(Region region)
        {
            await dbContext.Regions.AddAsync(region);
            await dbContext.SaveChangesAsync();
            return region;
        }

        public async Task<Region?> updateRegionAsync(Guid id ,  Region region)
        {
            var checkRegion = await dbContext.Regions.FindAsync(id);
            if (checkRegion == null)
            {
                return null;
            }
            checkRegion.Code = region.Code;
            checkRegion.Name = region.Name; 
            checkRegion.RegionImageURL = region.RegionImageURL;


            await dbContext.SaveChangesAsync();


            return checkRegion;
        }

        public async Task<Region?> deleteRegionAsync(Guid id)
        {
            var checkRegion = dbContext.Regions.FirstOrDefault(x => x.Id == id);
            if(checkRegion == null)
            {
                return null;
            }
            dbContext.Regions.Remove(checkRegion);
            await dbContext.SaveChangesAsync();
            return checkRegion;
        }

      
    }
}
