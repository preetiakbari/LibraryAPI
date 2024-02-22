using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementAPIDemo.Repository.IRepository
{
    public interface IFileReadBytesRepository
    {
        Task<string> DownloadFile(string url);
    }
}
