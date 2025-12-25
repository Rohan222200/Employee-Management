using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeManagement.Core.Models
{
    public class City
    {
        [Key]
        public int Row_Id { get; set; }

        [Required]
        public int StateId { get; set; }

        [Required]
        [StringLength(100)]
        public string CityName { get; set; }
        public State State { get; set; }
    }
}
