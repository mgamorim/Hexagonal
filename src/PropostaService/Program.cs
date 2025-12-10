using Microsoft.EntityFrameworkCore;
using PropostaService.Api;
using PropostaService.Application.Services;
using PropostaService.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<ProposalDbContext>(options =>
{
    options.UseSqlServer(connectionString);
});

builder.Services.AddScoped<IProposalRepository, EfCoreProposalRepository>();
builder.Services.AddScoped<IProposalService, ProposalService>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapProposalsEndpoints();

app.Run();
