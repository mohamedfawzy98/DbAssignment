using DB.Domaine.Model;

namespace DbAssignment.Mark.Requset
{
    public class MarkRequset
    {
        public int StudentId { get; set; }
        public int ClassId { get; set; }
        public decimal ExamMark { get; set; }
        public decimal AssignmentMark { get; set; }
    }
}
