using LibraryManagementAPIDemo.Repository.IRepository;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementAPIDemo.Repository
{
    public class FileReadBytesRepository : IFileReadBytesRepository
    {
        public async Task<string> DownloadFile(string url)
        {
            byte[] fileContent = await System.IO.File.ReadAllBytesAsync(url);
            var base64File = Convert.ToBase64String(fileContent);
            return base64File;
        }
    }
}
