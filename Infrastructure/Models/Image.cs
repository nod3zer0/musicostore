using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Models
{
    public class Image
    {
        public int Id { get; set; }
        public byte[] Data { get; set; } = Array.Empty<byte>();
        public string FilePath { get; set; } = string.Empty;
    }

}
