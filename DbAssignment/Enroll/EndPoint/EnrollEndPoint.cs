using DB.Application.InterFace;
using DB.Domaine.Model;
using DbAssignment.Enroll.Requset;
using FastEndpoints;

namespace DbAssignment.Enroll.EndPoint
{
    public class EnrollEndPoint : Endpoint<EnrollRequset>
    {
        private readonly IGenaricRepo<Enrollment> _genaricRepo;
        private readonly IGenaricRepo<DB.Domaine.Model.Class> _genaricRepoClass;
        private readonly IGenaricRepo<Student> _genaricRepoStudent;

        public EnrollEndPoint(IGenaricRepo<Enrollment> genaricRepo, IGenaricRepo<DB.Domaine.Model.Class> genaricRepoClass, IGenaricRepo<Student> genaricRepoStudent)
        {
            _genaricRepo = genaricRepo;
            _genaricRepoStudent = genaricRepoStudent;
            _genaricRepoClass = genaricRepoClass;
        }
        public override void Configure()
        {
            Post("/api/enrollments/enroll");
            AllowAnonymous();
        }

        public override async Task HandleAsync(EnrollRequset req, CancellationToken ct)
        {
            if (req is { })
            {


                try
                {
                    var getId = await _genaricRepo.GetAll();
                    var CheckData = getId.FirstOrDefault(x => x.ClassId == req.ClassId && x.StudentId == req.StudentId);

                    if (CheckData != null)
                        await Send.OkAsync("Thec Class Already Enroll To Student");

                    var checkClass = await _genaricRepoClass.GetById(req.ClassId);
                    if (checkClass == null)
                    {
                        await Send.NotFoundAsync();
                        return;
                    }

                    var checkStudent = await _genaricRepoStudent.GetById(req.ClassId);
                    if (checkStudent == null)
                    {
                        await Send.NotFoundAsync();
                        return;
                    }

                    getId = getId.ToList();
                    var student = new Enrollment()
                    {
                        ClassId = req.ClassId,
                        StudentId = req.StudentId,
                        EnrollmentDate = req.EnrollmentDate,
                        Id = getId.Count() + 1
                    };

                    await _genaricRepo.Add(student);
                    await Send.CreatedAtAsync($"api//enrollments/{student.Id}", student);
                }
                catch (Exception ex)
                {

                    Logger.LogError(ex, "");

                    await Send.ErrorsAsync(500, ct);
                }
            }
            else
                await Send.NotFoundAsync();
        }
    }
}
