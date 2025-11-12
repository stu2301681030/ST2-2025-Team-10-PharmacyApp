using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace PharmacyApp.Models
{
    public class Supplier
    {
        public int Id { get; set; }
        
        [Required] 
        public string Name { get; set; } = string.Empty;
        
        public string? Phone { get; set; }
        public ICollection<Medicine>? Medicines { get; set; }
    }
}