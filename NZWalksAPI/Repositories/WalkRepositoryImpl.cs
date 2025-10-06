using Microsoft.EntityFrameworkCore;
using NZWalksAPI.Data;
using NZWalksAPI.Models.Domains;

namespace NZWalksAPI.Repositories
{
    public class WalkRepositoryImpl : IWalkRepository
    {
        private readonly NZWalksDbContext dbContext;

        public WalkRepositoryImpl(NZWalksDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<Walk> addWalkAsync(Walk walk)
        {
            await dbContext.Walks.AddAsync(walk);
            Console.WriteLine("Saving to DB context...");
            await dbContext.SaveChangesAsync();

            return walk;
        }

        public async Task<Walk?> deleteWalkAsync(Guid id)
        {
            var walksDomain = await dbContext.Walks.FirstOrDefaultAsync(x => x.Id == id);
            if (walksDomain == null) 
            {
                return null;
            }
            dbContext.Walks.Remove(walksDomain);
            await dbContext.SaveChangesAsync(); 
            return walksDomain;
        }

        public async Task<Walk?> getWalkById(Guid id)
        {
            var walksDomain = await dbContext.Walks.
                Include("Difficulty").Include("Region").
                FirstOrDefaultAsync(x => x.Id == id);
            if (walksDomain == null)
            {
                return null;
            }
           
            return walksDomain;
        }

        public async Task<List<Walk>> listWalksAsync
            ( 
                string? filterOn =null, string? filterQuery=null, 
                string? sortBy =null, string? sortOrder = "asc", 
                int currentPage=1, int pageSize=4
            )
        {
            var walkList =  dbContext.Walks.Include("Difficulty").Include("Region").AsQueryable();

            if(!string.IsNullOrWhiteSpace(filterOn) && !string.IsNullOrWhiteSpace(filterQuery))
            {
                switch (filterOn?.ToLower())
                {
                    case "name":
                        walkList = walkList.Where(x => x.Name.ToLower().Contains(filterQuery.ToLower()));
                        break;
                    case "description":
                        walkList = walkList.Where(x => x.Description.ToLower().Contains(filterQuery.ToLower()));
                        break;
                }
            }
           
            


            bool order = sortOrder == "asc";
          
            
            switch(sortBy?.ToLower())
            {
                case "name": walkList = order ? walkList.OrderBy(x => x.Name) 
                                                 : walkList.OrderByDescending(x => x.Name);
                    Console.WriteLine("Hello");
                                        break;

                case "lengthinkm" : walkList = order ? walkList.OrderBy(x => x.LengthInKm)
                                                        : walkList.OrderByDescending(x => x.LengthInKm);
                                        break;
            }

            int offset = (currentPage - 1) * pageSize;
            return await walkList.Skip(offset).Take(pageSize).ToListAsync();
            //return await walkList.ToListAsync();
        }

        public async Task<Walk?> updateWalkAsync(Guid id, Walk walk)
        {
            var existingWalk = await dbContext.Walks.FirstOrDefaultAsync(x => x.Id == id);
            if(existingWalk == null)
            {
                return null;
            }
            existingWalk.Name = walk.Name;
            existingWalk.Description = walk.Description;
            existingWalk.LengthInKm = walk.LengthInKm;
            existingWalk.WalkImageURL= walk.WalkImageURL;
            existingWalk.DifficultyID = walk.DifficultyID;
            existingWalk.RegionId = walk.RegionId;

            await dbContext.SaveChangesAsync();

            return existingWalk;
        }
    }
}
