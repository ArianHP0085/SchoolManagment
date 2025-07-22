using SchoolManagment.Domain.Entities.Abstracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static SchoolManagment.Domain.Enums;

namespace SchoolManagment.Domain.Entities
{
    public class Student : Person
    {
        public Major Major { get; set; }

    }
}
