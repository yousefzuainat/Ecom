using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecom.Core.Serviecs
{
    public interface IImagesManagmentService
    {
        Task<List<string>> UploadImagesAsync(IFormFileCollection files, string folderPath);
        void DeleteImageAsync(string imagePath);
    }
}
