using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LMS.BLL.Helper
{
    public static class FileUploader
    {

        public static async Task<string> UploadAsync(IFormFile file, string folder)
        {
            // Get Folder Directory
            string directory = Directory.GetCurrentDirectory() + "/wwwroot/" + folder;

            // Get File Name
            string fileName = Path.GetFileName(file.FileName);


            // Combine and generate finale image page
            string finalPath = Path.Combine(directory, fileName);


            // Save
            using (var stream = new FileStream(finalPath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return fileName;
        }
    }
}
