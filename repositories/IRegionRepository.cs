using Microsoft.EntityFrameworkCore.Update.Internal;
using NZWalksS.API.Models.Domain;
using System.Runtime.InteropServices;

namespace NZWalksS.API.repositories
{
    public interface IRegionRepository
    {
        Task<List<Region>> GetAllAsync();

        Task<Region?> GetByIdAsync(Guid Id);

        Task<Region> CreateAsync(Region region);

        Task<Region?> UpdateAsync(Guid id, Region region);

        Task<Region?> DeleteAsync(Guid id);
    }
}
