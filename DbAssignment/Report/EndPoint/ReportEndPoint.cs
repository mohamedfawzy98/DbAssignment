using DB.Application.InterFace;
using DB.Domaine.Model;
using DbAssignment.Report.Requset;
using FastEndpoints;

namespace DbAssignment.Report.EndPoint
{
    public class ReportEndPoint : Endpoint<ReportRequset>
    {
        private readonly IGenaricRepo<DB.Domaine.Model.Mark> _genaricRepo;
        private readonly IGenaricRepo<DB.Domaine.Model.Class> _genaricRepoClass;
        private readonly IGenaricRepo<Enrollment> _genaricEnrollment;

        public ReportEndPoint(IGenaricRepo<DB.Domaine.Model.Class> genaricRepoClass,IGenaricRepo<DB.Domaine.Model.Mark> genaricRepo, IGenaricRepo<Enrollment> genaricEnrollment)
        {
            _genaricRepo = genaricRepo;
            _genaricEnrollment = genaricEnrollment;
            _genaricRepoClass = genaricRepoClass;
        }

        public override void Configure()
        {
            Get("/api/Students/{StudentId}/report");
            AllowAnonymous();
        }

      

        public override async Task HandleAsync(ReportRequset req, CancellationToken ct)
        {
            if (req is null)
            {
                await Send.NotFoundAsync();
                return;
            }

            try
            {
                var enrollments = await _genaricEnrollment.GetAll();
                var studentEnrollments = enrollments
                    .Where(x => x.StudentId == req.StudentId)
                    .ToList();

                if (!studentEnrollments.Any())
                {
                    await Send.NoContentAsync();
                    return;
                }

                var allMarks = await _genaricRepo.GetAll();
                var studentMarks = allMarks
                    .Where(x => x.StudentId == req.StudentId)
                    .ToList();

                if (!studentMarks.Any())
                {
                    await Send.NoContentAsync();
                    return;
                }

                var marksByCourse = studentMarks
                    .GroupBy(x => x.ClassId)
                    .Select(g => new
                    {
                        CourseId = g.Key,
                        TotalMark = g.Sum(x => x.ExamMark),
                        AverageMark = g.Average(x => x.ExamMark)
                    })
                    .ToList();

                var overallAverage = marksByCourse.Average(x => x.AverageMark);

                var result = new
                {
                    StudentId = req.StudentId,
                    AverageAllCourses = overallAverage,
                    Courses = marksByCourse
                };

                await Send.OkAsync(result);
            }
            catch (Exception ex)
            {

                Logger.LogError(ex, "");

                await Send.ErrorsAsync(500, ct);
            }
        }

    }
}
