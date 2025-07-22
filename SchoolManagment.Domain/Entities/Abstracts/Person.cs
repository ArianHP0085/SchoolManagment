using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static SchoolManagment.Domain.Enums;

namespace SchoolManagment.Domain.Entities.Abstracts
{
    public abstract class Person
    {
        [Key]
        public long Id { get; set; }
        [Required]
        [MaxLength(100)]
        public string FirstName { get; set; }
        [Required]
        required public string LastName { get; set; }
        public Role Role { get; }
    }
}
