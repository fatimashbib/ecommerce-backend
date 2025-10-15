using System.Threading.Tasks;

namespace Application.Common.Interfaces
{
    public interface IImageService
    {
        Task<string> SaveImageAsync(byte[] imageData, string fileName, string contentType);
        void DeleteImage(string imageUrl);
        string GetImageUrl(string fileName);
    }
}