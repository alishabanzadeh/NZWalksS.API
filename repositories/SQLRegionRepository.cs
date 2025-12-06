using Microsoft.EntityFrameworkCore;
using NZWalksS.API.Data;
using NZWalksS.API.Models.Domain;

namespace NZWalksS.API.repositories
{
    public class SQLRegionRepository : IRegionRepository
    {
        private readonly NZWalksDbContext dbContext;

        public SQLRegionRepository(NZWalksDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<Region> CreateAsync(Region region)
        {
            await dbContext.Regions.AddAsync(region);
            await dbContext.SaveChangesAsync();
            return region;
        }


        public async Task<Region?> DeleteAsync(Guid id)
        {
            var exsistingRegion = await dbContext.Regions.FirstOrDefaultAsync(x => x.Id == id);

            if (exsistingRegion == null)
            {
                return null;
            }

             dbContext.Regions.Remove(exsistingRegion);
             await dbContext.SaveChangesAsync();
             return exsistingRegion;


        }

        public async Task<List<Region>> GetAllAsync()
        {
            return await dbContext.Regions.ToListAsync(); 
        }

        public async Task<Region?> GetByIdAsync(Guid Id)
        {
           return await dbContext.Regions.FirstOrDefaultAsync(x => x.Id == Id);  
        }

        public async Task<Region?> UpdateAsync(Guid id, Region region)
        {
            var existingRegion = await dbContext.Regions.FirstOrDefaultAsync(x => x.Id == id);

            if (existingRegion != null)
            {
                return null;
            }

            existingRegion.Code = region.Code;
            existingRegion.Name = region.Name;
            existingRegion.RegionImgUrl = region.RegionImgUrl;

            await dbContext.SaveChangesAsync(); 
            return existingRegion;
        }
    }
}
