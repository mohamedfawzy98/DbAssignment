using FastEndpoints;

namespace DbAssignment.Class.Requset
{
    public class DeleteClassRequset
    {
        [FromQuery]
        public int Id { get; set; }
    }
}
