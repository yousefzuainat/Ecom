using Ecom.Core.Serviecs;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecom.Infrastructure.Repositries.Service
{
    public class ImagesManagmentService : IImagesManagmentService
    {
        public async Task<List<string>> UploadImagesAsync(IFormFileCollection files, string folderPath)
        {
            var SaveImgSrc = new List<string>();
            var ImgDirectory = Path.Combine("wwwroot", "Images", folderPath);

            if (Directory.Exists(ImgDirectory) == false)
            {
                Directory.CreateDirectory(ImgDirectory);
            }

            foreach (var item in files)
            {
                if (item.Length > 0)
                {
                    var ImgName = item.FileName;
                    var root = Path.Combine(ImgDirectory, ImgName);

                    using (FileStream stream = new FileStream(root, FileMode.Create))
                    { 
                        await item.CopyToAsync(stream);
                    }
                    SaveImgSrc.Add(ImgName);
                }
            }
            return SaveImgSrc;
        }

        public void DeleteImageAsync(string imagePath)
        {
            var root = Path.Combine("wwwroot", imagePath);

            if (File.Exists(root))
            {
                File.Delete(root); 
            }
        }
    }
}
