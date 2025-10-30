using DB.Application.InterFace;
using DB.Domaine.Model;
using DbAssignment.Mark.Requset;
using FastEndpoints;

namespace DbAssignment.Mark.EndPoint
{
    public class MarkEndPoint : Endpoint<MarkRequset>
    {
        private readonly IGenaricRepo<DB.Domaine.Model.Mark> _genaricRepo;
        private readonly IGenaricRepo<Enrollment> _genaricEnrollment;

        public MarkEndPoint(IGenaricRepo<DB.Domaine.Model.Mark> genaricRepo,IGenaricRepo<Enrollment> genaricEnrollment)
        {
            _genaricRepo = genaricRepo;
            _genaricEnrollment = genaricEnrollment;
        }

        public override void Configure()
        {
            Post("/api/Marks");
            AllowAnonymous();
        }

        public override async Task HandleAsync(MarkRequset req, CancellationToken ct)
        {
            if (req is { })
            {

                try
                {

                    var getId = await _genaricRepo.GetAll();

                    var checkenroll = await _genaricEnrollment.GetAll();
                    var checkEnroll = checkenroll.FirstOrDefault(x => x.StudentId == req.StudentId && x.ClassId == req.ClassId);
                    if (checkEnroll == null)
                        throw new Exception("Please Enroll Class To Student First");



                    getId = getId.ToList();
                    var markstudent = new DB.Domaine.Model.Mark()
                    {
                        ClassId = req.ClassId,
                        StudentId = req.StudentId,
                        AssignmentMark = req.AssignmentMark,
                        ExamMark = req.ExamMark,
                        Id = getId.Count() + 1
                    };

                    await _genaricRepo.Add(markstudent);
                    await Send.CreatedAtAsync($"/api/enrollments/{markstudent.Id}", markstudent);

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
