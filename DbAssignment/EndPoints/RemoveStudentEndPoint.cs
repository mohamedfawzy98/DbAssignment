using DB.Application.InterFace;
using DB.Domaine.Model;
using DbAssignment.Requset;
using FastEndpoints;
using Namotion.Reflection;

namespace DbAssignment.EndPoints
{
    public class RemoveStudentEndPoint : Endpoint<RemoveStudentRequset>
    {
        private readonly IGenaricRepo<Student> _genaricRepo;

        public RemoveStudentEndPoint(IGenaricRepo<Student> genaricRepo)
        {
            _genaricRepo = genaricRepo;
        }
        public override void Configure()
        {
            Delete("/api/Students/{Id}");
            AllowAnonymous();
        }
        public override async Task HandleAsync(RemoveStudentRequset req, CancellationToken ct)
        {
            try
            {
                var GetData = await _genaricRepo.GetById(req.Id);
                if (GetData != null)
                {
                    await _genaricRepo.Delete(GetData);
                    await Send.CreatedAtAsync($"/api/Students/{GetData.Id}", GetData);

                }
                else
                {
                    await Send.NoContentAsync(ct);
                    return;
                }
            }
            catch (Exception ex)
            {

                Logger.LogError(ex, "");
                await Send.ErrorsAsync(500, ct);
            }

            
        }
    }
}
