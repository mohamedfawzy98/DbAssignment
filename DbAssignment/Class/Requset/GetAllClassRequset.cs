namespace DbAssignment.Class.Requset
{
    public class GetAllClassRequset
    {
        public string Name { get; set; } = null!;
        public string Teatcher { get; set; } = null!;
        public string? Description { get; set; }
        public int Id { get; set; }
        public int page = 1;
       public int pagesize = 10;
    }
}
