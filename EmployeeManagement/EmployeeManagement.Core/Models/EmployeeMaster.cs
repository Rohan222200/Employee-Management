using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeManagement.Core.Models
{
    public class EmployeeMaster
    {
        [Key]
        public int Row_Id { get; set; }

        [Required]
        [StringLength(8)]
        public string EmployeeCode { get; set; }

        [Required]
        [StringLength(50)]
        public string FirstName { get; set; }

        [StringLength(50)]
        public string LastName { get; set; }

        [Required]
        public int CountryId { get; set; }

        [Required]
        public int StateId { get; set; }

        [Required]
        public int CityId { get; set; }

        [Required]
        [StringLength(100)]
        [EmailAddress]
        public string EmailAddress { get; set; }

        [Required]
        [StringLength(15)]
        public string MobileNumber { get; set; }

        [Required]
        [StringLength(12)]
        public string PanNumber { get; set; }

        [Required]
        [StringLength(20)]
        public string PassportNumber { get; set; }

        [StringLength(100)]
        public string? ProfileImage { get; set; }

        public byte? Gender { get; set; }  // tinyint

        [Required]
        public bool IsActive { get; set; }

        [Required]
        public DateTime? DateOfBirth { get; set; }

        public DateTime? DateOfJoinee { get; set; }

        [Required]
        public DateTime? CreatedDate { get; set; }

        public DateTime? UpdatedDate { get; set; }

        
        public bool IsDeleted { get; set; }

        public DateTime? DeletedDate { get; set; }

        public Country Country { get; set; }
        public State State { get; set; }
        public City City { get; set; }
    }
}
