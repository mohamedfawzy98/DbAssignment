using DB.Application.InterFace;
using DB.Domaine.Model;
using DbAssignment.Class.Requset;
using FastEndpoints;

namespace DbAssignment.Class.EndPoint
{
    public class DeleteClassEndPoint : Endpoint<DeleteClassRequset>
    {
        private readonly IGenaricRepo<DB.Domaine.Model.Class> _genaricRepo;

        public DeleteClassEndPoint(IGenaricRepo<DB.Domaine.Model.Class> genaricRepo)
        {
            _genaricRepo = genaricRepo;
        }
        public override void Configure()
        {
            Delete("/api/Class/{Id}");
            AllowAnonymous();
        }
        public override async Task HandleAsync(DeleteClassRequset req, CancellationToken ct)
        {
            var GetData = await _genaricRepo.GetById(req.Id);
            if (GetData != null)
            {
                try
                {
                    await _genaricRepo.Delete(GetData);
                    await Send.CreatedAtAsync($"/api/Class/{GetData.Id}", GetData);
                }
                catch (Exception ex)
                {

                    Logger.LogError(ex, "");

                    await Send.ErrorsAsync(500, ct);
                }

            }
            else
                await Send.NoContentAsync(ct);
        }
    }
}
