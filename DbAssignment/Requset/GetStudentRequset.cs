namespace DbAssignment.Requset
{
    public class GetStudentRequset
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public int Age { get; set; }
        public int pagesize { get; set; }

        public int page { get; set; }
    }
}
