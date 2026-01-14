using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace DataAccessLayer.Models
{
    public class BaseEntity
    {
        [Key]
        public int Id { get; set; }
        
        [JsonIgnore]
        public DateTime Created { get; set; } = DateTime.Now;

        [JsonIgnore]
        public DateTime? Updated { get; set; }

        [JsonIgnore]
        public bool IsActive { get; set; } = true;
    }

}
