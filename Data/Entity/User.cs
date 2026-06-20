using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KutuphaneApp.Data.Entity
{
    public class User
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }

        [Required, MaxLength(11)]
        public string Tc {  get; set; }

        [Required, MaxLength(256)]
        public string Password {  get; set; }
       
    }
}
