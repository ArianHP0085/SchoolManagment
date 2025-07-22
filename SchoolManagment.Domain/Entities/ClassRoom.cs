using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static SchoolManagment.Domain.Enums;

namespace SchoolManagment.Domain.Entities
{
    public class ClassRoom
    {
        [Key]
        public long Id { get; set; }
        public int ClassNumber { get; set; }
        public string Name { get; set; }
        public Major ClassMajor { get; set; } 
        public List<User> Students { get; set; } = [];
    }
}
