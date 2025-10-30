using DB.Application.InterFace;
using DB.Domaine.Model;
using DbAssignment.Mark.Requset;
using FastEndpoints;

namespace DbAssignment.Mark.EndPoint
{
    public class AvgMarkEndPoint : Endpoint<AvgMarksRequset>
    {
        private readonly IGenaricRepo<DB.Domaine.Model.Mark> _genaricRepo;
        private readonly IGenaricRepo<DB.Domaine.Model.Class> _genaricRepoclass;
        private readonly IGenaricRepo<Enrollment> _genaricEnrollment;

        public AvgMarkEndPoint(IGenaricRepo<DB.Domaine.Model.Class> genaricRepoclass,IGenaricRepo<DB.Domaine.Model.Mark> genaricRepo, IGenaricRepo<Enrollment> genaricEnrollment)
        {
            _genaricRepo = genaricRepo;
            _genaricEnrollment = genaricEnrollment;
            _genaricRepoclass = genaricRepoclass;
        }

        public override void Configure()
        {
            Post("/api/Class/{ClassId}/averge-mark");
            AllowAnonymous();
        }

        public override async Task HandleAsync(AvgMarksRequset req, CancellationToken ct)
        {
            if (req is { })
            {
                var checkCourse = await _genaricRepoclass.GetById(req.ClassId);
                if (checkCourse == null)
                    throw new Exception("No data found for this Class");

                var checkCourseEnroll = await _genaricEnrollment.GetById(req.ClassId);
                if (checkCourseEnroll == null)
                    throw new Exception("No data found for this Class");

                try
                {
                    var GetData = await _genaricRepo.GetAll();
                    GetData = GetData.Where(x => x.ClassId == req.ClassId);
                    if (GetData != null)
                    {
                        var TotalMark = GetData.Sum(x => x.ExamMark);
                        var GetTotalStudent = GetData
                            .Where(x => x.StudentId != null)
                            .Select(x => x.StudentId)
                            .Distinct()
                            .Count();

                        var Avg = TotalMark / GetTotalStudent;
                        await Send.OkAsync($"Avg Marks All Student In Class {req.ClassId} - {Avg}");

                    }
                    else
                    {
                        await Send.NoContentAsync();
                        return;
                    }
                }
                catch (Exception ex)
                {

                    Logger.LogError(ex, "Error for Class {ClassId}", req.ClassId);

                    await Send.ErrorsAsync(500, ct);
                    
                }
            }
            else
                await Send.NotFoundAsync();

        }
    }
}
