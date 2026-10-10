using NZWalksS.API.Models.Domain;
using System.Net;

namespace NZWalksS.API.repositories
{
    public interface IImageRepository
    {
        Task<Image> Upload(Image image);
    }
}
