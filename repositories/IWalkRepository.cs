using NZWalksS.API.Models.Domain;

namespace NZWalksS.API.repositories
{
    public interface IWalkRepository
    {
       Task<Walk> CreateAsync(Walk walk);
    }
}
