using BibliotecaComunitaria.Application.Abstractions;
using BibliotecaComunitaria.Application.DTOs;
using BibliotecaComunitaria.Infrastructure.Persistence.Mongo;
using MongoDB.Driver;

namespace BibliotecaComunitaria.Infrastructure.Repositories;

public class EmprestimoReadRepository : IEmprestimoReadRepository
{
    private readonly MongoContext _mongoContext;

    public EmprestimoReadRepository(MongoContext mongoContext)
    {
        _mongoContext = mongoContext;
    }

    public async Task<IReadOnlyCollection<EmprestimoDto>> ListarAsync(CancellationToken cancellationToken = default)
    {
        var items = await _mongoContext.Emprestimos
            .Find(_ => true)
            .ToListAsync(cancellationToken);

        return items
            .Select(item => new EmprestimoDto
            {
                Id = item.Id,
                LivroId = item.LivroId,
                LivroTitulo = item.LivroTitulo,
                DataEmprestimo = item.DataEmprestimo,
                DataDevolucao = item.DataDevolucao,
                Status = item.Status
            })
            .ToList();
    }
}