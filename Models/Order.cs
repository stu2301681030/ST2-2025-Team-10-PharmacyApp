using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PharmacyApp.Models
{
    public class Order
    {
        public int Id { get; set; }

        [Display(Name = "Дата на създаване")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

       
        [Display(Name = "Клиент")]
        public int? CustomerId { get; set; }
        public Customer? Customer { get; set; }

    
        public ICollection<OrderItem>? OrderItems { get; set; }
    }
}
