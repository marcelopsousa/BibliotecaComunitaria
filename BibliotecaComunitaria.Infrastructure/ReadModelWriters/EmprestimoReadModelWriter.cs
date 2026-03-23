using BibliotecaComunitaria.Application.Abstractions;
using BibliotecaComunitaria.Domain.Enums;
using BibliotecaComunitaria.Infrastructure.Persistence.Mongo;
using BibliotecaComunitaria.Infrastructure.Persistence.Mongo.Documents;
using BibliotecaComunitaria.Infrastructure.Persistence.SqlServer;
using BibliotecaComunitaria.Infrastructure.Persistence.SqlServer.Entities;
using Microsoft.EntityFrameworkCore;
using MongoDB.Driver;

namespace BibliotecaComunitaria.Infrastructure.ReadModelWriters;

public class EmprestimoReadModelWriter : IEmprestimoReadModelWriter
{
    private readonly BibliotecaSqlContext _sqlContext;
    private readonly MongoContext _mongoContext;

    public EmprestimoReadModelWriter(
        BibliotecaSqlContext sqlContext,
        MongoContext mongoContext)
    {
        _sqlContext = sqlContext;
        _mongoContext = mongoContext;
    }

    public async Task UpsertAsync(Guid emprestimoId, CancellationToken cancellationToken = default)
    {
        var emprestimo = await _sqlContext.Set<EmprestimoEntity>()
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == emprestimoId, cancellationToken);

        if (emprestimo is null)
            return;

        var livro = await _sqlContext.Set<LivroEntity>()
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == emprestimo.LivroId, cancellationToken);

        var dataEmprestimoUtc = DateTime.SpecifyKind(emprestimo.DataEmprestimo, DateTimeKind.Utc);

        DateTime? dataDevolucaoUtc = emprestimo.DataDevolucao.HasValue
            ? DateTime.SpecifyKind(emprestimo.DataDevolucao.Value, DateTimeKind.Utc)
            : null;

        var document = new EmprestimoReadModel
        {
            Id = emprestimo.Id,
            LivroId = emprestimo.LivroId,
            LivroTitulo = livro?.Titulo ?? string.Empty,
            DataEmprestimo = dataEmprestimoUtc,
            DataDevolucao = dataDevolucaoUtc,
            Status = ((StatusEmprestimo)emprestimo.Status).ToString()
        };

        var filter = Builders<EmprestimoReadModel>.Filter.Eq(x => x.Id, document.Id);

        await _mongoContext.Emprestimos.ReplaceOneAsync(
            filter,
            document,
            new ReplaceOptions { IsUpsert = true },
            cancellationToken);
    }
}