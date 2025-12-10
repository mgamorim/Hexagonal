using Microsoft.EntityFrameworkCore;
using ContratacaoService.Api;
using ContratacaoService.Application.Services;
using ContratacaoService.Infrastructure.External;
using ContratacaoService.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<ContractDbContext>(options =>
{
    options.UseSqlServer(connectionString);
});

builder.Services.AddScoped<IContractRepository, EfCoreContractRepository>();

builder.Services.AddHttpClient<IProposalStatusProvider, HttpProposalStatusProvider>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration["PropostaService:BaseUrl"]!);
});

builder.Services.AddScoped<IContractService, ContractService>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapContractsEndpoints();

app.Run();
