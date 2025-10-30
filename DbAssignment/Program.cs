using DB.Application.InterFace;
using DB.Domaine.Model;
using DB.infracture.Repo;
using DbAssignment.HandelError;
using FastEndpoints;
using FastEndpoints.Swagger;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddFastEndpoints();

builder.Services.AddSingleton<IGenaricRepo<Student>, Repository<Student>>();
builder.Services.AddSingleton<IGenaricRepo<Enrollment>, Repository<Enrollment>>();
builder.Services.AddSingleton<IGenaricRepo<DB.Domaine.Model.Mark>, Repository<DB.Domaine.Model.Mark>>();
builder.Services.AddSingleton<IGenaricRepo<DB.Domaine.Model.Class>, Repository<DB.Domaine.Model.Class>>();
builder.Services.AddSwaggerDocument();

var app = builder.Build();

// Configure the HTTP request pipeline.
//if (app.Environment.IsDevelopment())
//{
//    app.UseSwagger();
//    app.UseSwaggerUI();
//}

app.UseHttpsRedirection();
app.UseMiddleware<GlobalExceptionMiddleware>();

app.UseFastEndpoints();
app.UseSwaggerGen();

app.Run();


