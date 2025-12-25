using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeManagement.Core.Models
{
    public class Country
    {
        [Key]
        public int Row_Id { get; set; }

        [Required]
        [StringLength(100)]
        public string CountryName { get; set; }

    }
}
