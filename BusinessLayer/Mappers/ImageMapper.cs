using Infrastructure.Models;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Mappers
{
    public static class ImageMapper
    {
        public static Image? ToEntity(IFormFile? file)
        {
            if (file == null || file.Length == 0)
            {
                return null;
            }

            using var ms = new MemoryStream();
            file.CopyTo(ms);

            return new Image
            {
                Data = ms.ToArray(),
                FilePath = file.FileName
            };
        }
    }
}
