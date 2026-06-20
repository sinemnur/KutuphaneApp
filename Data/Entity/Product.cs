using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KutuphaneApp.Data.Entity
{
    public class Product
    {
        [Key]
        public int Id { get; set; }

        public string ProductName { get; set; }
        public string Author { get; set; }
        public DateTime PublicationDate { get; set; } 
        public int PrintCount { get; set; }
        public string? Translator {  get; set; }
        public string Publisher { get; set; }
        public int CategoryId { get; set; }
        public Category Category { get; set; }
    }
}
