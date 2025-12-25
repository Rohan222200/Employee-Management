using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeManagement.Core.Models
{
    public class State
    {
        [Key]
        public int Row_Id { get; set; }

        [Required]
        public int CountryId { get; set; }

        [Required]
        [StringLength(100)]
        public string StateName { get; set; }
        public Country Country { get; set; }
    }
}
