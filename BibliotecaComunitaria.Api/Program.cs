using BibliotecaComunitaria.Application.Abstractions;
using BibliotecaComunitaria.Application.Commands.CriarLivro;
using BibliotecaComunitaria.Application.Commands.DevolverEmprestimo;
using BibliotecaComunitaria.Application.Commands.SolicitarEmprestimo;
using BibliotecaComunitaria.Application.Queries.ListarEmprestimos;
using BibliotecaComunitaria.Application.Queries.ListarLivros;
using BibliotecaComunitaria.Application.Queries.ObterLivroPorId;
using BibliotecaComunitaria.Domain.Repositories;
using BibliotecaComunitaria.Infrastructure.Persistence;
using BibliotecaComunitaria.Infrastructure.Persistence.Mongo;
using BibliotecaComunitaria.Infrastructure.Persistence.SqlServer;
using BibliotecaComunitaria.Infrastructure.Repositories;
using BibliotecaComunitaria.Infrastructure.ReadModelWriters;
using BibliotecaComunitaria.Api.Middlewares;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<BibliotecaSqlContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("SqlServer")));

builder.Services.Configure<MongoDbSettings>(
    builder.Configuration.GetSection("MongoDb"));

builder.Services.AddSingleton<MongoContext>();

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

builder.Services.AddScoped<ILivroRepository, LivroRepository>();
builder.Services.AddScoped<IEmprestimoRepository, EmprestimoRepository>();

builder.Services.AddScoped<ILivroReadRepository, LivroReadRepository>();
builder.Services.AddScoped<IEmprestimoReadRepository, EmprestimoReadRepository>();

builder.Services.AddScoped<CriarLivroHandler>();
builder.Services.AddScoped<SolicitarEmprestimoHandler>();
builder.Services.AddScoped<DevolverEmprestimoHandler>();

builder.Services.AddScoped<ObterLivroPorIdHandler>();
builder.Services.AddScoped<ListarLivrosHandler>();
builder.Services.AddScoped<ListarEmprestimosHandler>();

builder.Services.AddScoped<ILivroReadModelWriter, LivroReadModelWriter>();
builder.Services.AddScoped<IEmprestimoReadModelWriter, EmprestimoReadModelWriter>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseAuthorization();
app.MapGet("/", () => Results.Redirect("/swagger"));
app.MapControllers();
app.Run();