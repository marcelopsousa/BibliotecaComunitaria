using BibliotecaComunitaria.Application.Abstractions;
using BibliotecaComunitaria.Application.DTOs;
using BibliotecaComunitaria.Infrastructure.Persistence.Mongo;
using MongoDB.Driver;

namespace BibliotecaComunitaria.Infrastructure.Repositories;

public class LivroReadRepository : ILivroReadRepository
{
    private readonly MongoContext _mongoContext;

    public LivroReadRepository(MongoContext mongoContext)
    {
        _mongoContext = mongoContext;
    }

    public async Task<LivroDto?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var item = await _mongoContext.Livros
            .Find(x => x.Id == id)
            .FirstOrDefaultAsync(cancellationToken);

        if (item is null)
            return null;

        return new LivroDto
        {
            Id = item.Id,
            Titulo = item.Titulo,
            Autor = item.Autor,
            AnoPublicacao = item.AnoPublicacao,
            QuantidadeDisponivel = item.QuantidadeDisponivel
        };
    }

    public async Task<IReadOnlyCollection<LivroDto>> ListarAsync(CancellationToken cancellationToken = default)
    {
        var items = await _mongoContext.Livros
            .Find(_ => true)
            .ToListAsync(cancellationToken);

        return items
            .Select(item => new LivroDto
            {
                Id = item.Id,
                Titulo = item.Titulo,
                Autor = item.Autor,
                AnoPublicacao = item.AnoPublicacao,
                QuantidadeDisponivel = item.QuantidadeDisponivel
            })
            .ToList();
    }
}