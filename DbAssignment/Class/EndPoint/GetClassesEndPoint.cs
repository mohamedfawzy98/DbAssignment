using DB.Application.InterFace;
using DbAssignment.Class.Requset;
using FastEndpoints;

namespace DbAssignment.Class.EndPoint
{
    public class GetClassesEndPoint : Endpoint<GetAllClassRequset>
    {
        private readonly IGenaricRepo<DB.Domaine.Model.Class> _genaricRepo;

        public GetClassesEndPoint(IGenaricRepo<DB.Domaine.Model.Class> genaricRepo)
        {
            _genaricRepo = genaricRepo;
        }

        public override void Configure()
        {
            Get("/api/Class");
            AllowAnonymous();
        }

        public override async Task HandleAsync(GetAllClassRequset req, CancellationToken ct)
        {
            int page = req?.page ?? 1;
            int pagesize = req?.pagesize ?? 10;

            if (req is { })
            {
                try
                {
                    var GetClass = await _genaricRepo.GetAll();

                    var result = GetClass
                        .Skip((page - 1) * pagesize)
                        .Take(pagesize)
                        .ToList();

                    await Send.OkAsync(result, ct);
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
