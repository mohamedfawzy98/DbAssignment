using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DB.Domaine.Model
{
    public class Mark : IEntity
    {
        public int StudentId { get; set; }
        public int ClassId { get; set; }
        public decimal ExamMark { get; set; }
        public decimal AssignmentMark { get; set; }
        public Student? Student { get; set; }
        public Class? Class { get; set; }
        public int Id { get; set; }
    }
}
