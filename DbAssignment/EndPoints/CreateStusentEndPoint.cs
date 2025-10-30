using DB.Application.InterFace;
using DB.Domaine.Model;
using DbAssignment.Requset;
using FastEndpoints;

namespace DbAssignment.EndPoints
{
    public class CreateStusentEndPoint : Endpoint<StudentRequset>
    {
        private readonly IGenaricRepo<Student> _genaricRepo;

        public CreateStusentEndPoint(IGenaricRepo<Student> genaricRepo)
        {
            _genaricRepo = genaricRepo;
        }
        public override void Configure()
        {
            Post("/api/Students/Create");
            AllowAnonymous();
        }

        public override async Task HandleAsync(StudentRequset req, CancellationToken ct)
        {
            if (req is { })
            {
                try
                {
                    var getId = await _genaricRepo.GetAll();
                    getId = getId.ToList();
                    var student = new Student()
                    {
                        LastName = req.LastName,
                        FirstName = req.FirstName,
                        Age = req.Age,
                        Id = getId.Count() + 1
                    };

                    await _genaricRepo.Add(student);
                    await Send.CreatedAtAsync($"/api/Students/{student.Id}", student);

                }
                catch (Exception ex)
                {

                    Logger.LogError(ex, "Cant create");

                    await Send.ErrorsAsync(500, ct);
                }
            }
            else
                await Send.NotFoundAsync();
        }
    }
}
