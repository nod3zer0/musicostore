using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Constants
{
    public static class ManufacturerCacheKeys
    {
        public const string AllManufacturers = "Manufacturers_All";
        public const string ActiveManufacturers = "Manufacturers_Active";
        public static string GetDetailKey(int manufacturerId) => $"Manufacturer_Detail_{manufacturerId}";
    }
}
