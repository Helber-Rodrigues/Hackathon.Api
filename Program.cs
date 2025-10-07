using Hackathon.Api.Services;


var builder = WebApplication.CreateBuilder(args);


// Serviços (pode trocar por DI se preferir)
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


var app = builder.Build();


if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}


app.MapControllers();


app.Run();