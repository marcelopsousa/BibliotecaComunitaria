using BibliotecaComunitaria.Application.Abstractions;
using BibliotecaComunitaria.Infrastructure.Persistence.Mongo;
using BibliotecaComunitaria.Infrastructure.Persistence.Mongo.Documents;
using BibliotecaComunitaria.Infrastructure.Persistence.SqlServer;
using BibliotecaComunitaria.Infrastructure.Persistence.SqlServer.Entities;
using Microsoft.EntityFrameworkCore;
using MongoDB.Driver;

namespace BibliotecaComunitaria.Infrastructure.ReadModelWriters;

public class LivroReadModelWriter : ILivroReadModelWriter
{
    private readonly BibliotecaSqlContext _sqlContext;
    private readonly MongoContext _mongoContext;

    public LivroReadModelWriter(
        BibliotecaSqlContext sqlContext,
        MongoContext mongoContext)
    {
        _sqlContext = sqlContext;
        _mongoContext = mongoContext;
    }

    public async Task UpsertAsync(Guid livroId, CancellationToken cancellationToken = default)
    {
        var livro = await _sqlContext.Set<LivroEntity>()
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == livroId, cancellationToken);

        if (livro is null)
            return;

        var document = new LivroReadModel
        {
            Id = livro.Id,
            Titulo = livro.Titulo,
            Autor = livro.Autor,
            AnoPublicacao = livro.AnoPublicacao,
            QuantidadeDisponivel = livro.QuantidadeDisponivel
        };

        var filter = Builders<LivroReadModel>.Filter.Eq(x => x.Id, document.Id);

        await _mongoContext.Livros.ReplaceOneAsync(
            filter,
            document,
            new ReplaceOptions { IsUpsert = true },
            cancellationToken);
    }
}