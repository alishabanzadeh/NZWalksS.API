using Microsoft.AspNetCore.Http.HttpResults;
using NZWalksS.API.Data;
using NZWalksS.API.Models.Domain;

namespace NZWalksS.API.repositories
{
    public class SQLWalkRepository : IWalkRepository
    {
        readonly NZWalksDbContext dbContext;

        public SQLWalkRepository(NZWalksDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public async Task<Walk> CreateAsync(Walk walk)
        {
            await dbContext.Walks.AddAsync(walk);
            await dbContext.SaveChangesAsync();
            return walk;
        }
    }
}
