using DB.Application.InterFace;
using DB.Domaine.Model;
using DbAssignment.Requset;
using FastEndpoints;

namespace DbAssignment.EndPoints
{
    public class GetStudentEndPoint : Endpoint<GetStudentRequset>
    {
        private readonly IGenaricRepo<Student> _genaricRepo;

        public GetStudentEndPoint(IGenaricRepo<Student> genaricRepo)
        {
            _genaricRepo = genaricRepo;
        }
        public override void Configure()
        {
            Get("/api/Students");
            AllowAnonymous();
        }

     
        public override async Task HandleAsync(GetStudentRequset req, CancellationToken ct)
        {
            int page = req?.page ?? 1;
            int pagesize = req?.pagesize ?? 10;

            try
            {
                var students = await _genaricRepo.GetAll();

                if (req.Id > 0)
                    students = students.Where(x => x.Id == req.Id).ToList();

                if (!string.IsNullOrWhiteSpace(req.FirstName))
                    students = students.Where(x => x.FirstName.Contains(req.FirstName)).ToList();

                if (!string.IsNullOrWhiteSpace(req.LastName))
                    students = students.Where(x => x.LastName.Contains(req.LastName)).ToList();

                if (req.Age > 0)
                    students = students.Where(x => x.Age == req.Age).ToList();

                var result = students
                    .Skip((page - 1) * pagesize)
                    .Take(pagesize)
                    .ToList();

                await Send.OkAsync(result, ct);
            }
            catch (Exception ex)
            {

                Logger.LogError(ex, "Cant Get Dat");

                await Send.ErrorsAsync(500, ct);
            }
        }

    }
}
