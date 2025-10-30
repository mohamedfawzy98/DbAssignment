using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DB.Domaine.Model
{
    public class Enrollment  : IEntity
    {
        public int StudentId { get; set; }
        public int ClassId { get; set; }
        public DateTime EnrollmentDate { get; set; } = DateTime.Now;
        public Student? Student { get; set; }
        public Class? Class { get; set; }
        public int Id { get; set; }
    }
}
