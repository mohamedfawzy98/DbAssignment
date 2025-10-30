
namespace DbAssignment.Enroll.Requset
{
    public class EnrollRequset
    {
        public int StudentId { get; set; }
        public int ClassId { get; set; }
        public DateTime EnrollmentDate { get; set; } = DateTime.Now;
    }
}
