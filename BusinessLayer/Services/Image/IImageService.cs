using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Services.Image
{
    public interface IImageService
    {
        Task<string> SaveImageAsync(IFormFile? file, CancellationToken ct);
        Task<bool> DeleteImageByUrlAsync(string? url, CancellationToken ct);
    }
}
