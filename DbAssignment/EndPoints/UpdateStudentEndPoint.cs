using DB.Application.InterFace;
using DB.Domaine.Model;
using FastEndpoints;

namespace DbAssignment.EndPoints
{
    public class UpdateStudentEndPoint : Endpoint<UpdateStudent>
    {
        private readonly IGenaricRepo<Student> _genaricRepo;

        public UpdateStudentEndPoint(IGenaricRepo<Student> genaricRepo)
        {
            _genaricRepo = genaricRepo;
        }

        public override void Configure()
        {
            Put("/api/Students/{id}");
            AllowAnonymous();
        }

        public override async Task HandleAsync(UpdateStudent req, CancellationToken ct)
        {
            var id = Route<int>("id");
            try
            {
                var student = await _genaricRepo.GetById(id);

                if (student is null)
                {
                    await Send.NotFoundAsync();
                    return;
                }

                student.FirstName = req.FirstName;
                student.LastName = req.LastName;
                student.Age = req.Age;

                await _genaricRepo.Update(student);

                await Send.OkAsync(student);
            }
            catch (Exception ex)
            {

                Logger.LogError(ex,"");

                await Send.ErrorsAsync(500, ct);
            }
        }
    }
}
