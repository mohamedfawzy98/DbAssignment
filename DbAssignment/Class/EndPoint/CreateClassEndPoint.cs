using DB.Application.InterFace;
using DB.Domaine.Model;
using DbAssignment.Class.Requset;
using FastEndpoints;

namespace DbAssignment.Class.EndPoint
{
    public class CreateClassEndPoint : Endpoint<CreateClassRequset>
    {
        private readonly IGenaricRepo<DB.Domaine.Model.Class> _genaricRepo;

        public CreateClassEndPoint(IGenaricRepo<DB.Domaine.Model.Class> genaricRepo)
        {
            _genaricRepo = genaricRepo;
        }

        public override void Configure()
        {
            Post("/api/Class/Create");
            AllowAnonymous();
        }

        public override async Task HandleAsync(CreateClassRequset req, CancellationToken ct)
        {
            if (req is { })
            {
                try
                {
                    var getId = await _genaricRepo.GetAll();
                    getId = getId.ToList();
                    var cl = new DB.Domaine.Model.Class()
                    {
                        Description = req.Description,
                        Name = req.Name,
                        Teatcher = req.Teatcher,
                        Id = getId.Count() + 1
                    };

                    await _genaricRepo.Add(cl);
                    await Send.CreatedAtAsync($"/api/Class/{cl.Id}", cl);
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
