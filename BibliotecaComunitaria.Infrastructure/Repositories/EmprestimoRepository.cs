using BibliotecaComunitaria.Domain.Entities;
using BibliotecaComunitaria.Domain.Repositories;
using BibliotecaComunitaria.Infrastructure.Mappers;
using BibliotecaComunitaria.Infrastructure.Persistence.SqlServer;
using BibliotecaComunitaria.Infrastructure.Persistence.SqlServer.Entities;
using Microsoft.EntityFrameworkCore;

namespace BibliotecaComunitaria.Infrastructure.Repositories;

public class EmprestimoRepository : IEmprestimoRepository
{
    private readonly BibliotecaSqlContext _context;
    private readonly DbSet<EmprestimoEntity> _dbSet;

    public EmprestimoRepository(BibliotecaSqlContext context)
    {
        _context = context;
        _dbSet = _context.Set<EmprestimoEntity>();
    }

    public async Task<Emprestimo?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await _dbSet
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        if (entity is null)
            return null;

        return EmprestimoMapper.ToDomain(entity);
    }

    public async Task AdicionarAsync(Emprestimo emprestimo, CancellationToken cancellationToken = default)
    {
        var entity = EmprestimoMapper.ToEntity(emprestimo);
        await _dbSet.AddAsync(entity, cancellationToken);
    }

    public async Task AtualizarAsync(Emprestimo emprestimo, CancellationToken cancellationToken = default)
    {
        var entity = await _dbSet
            .FirstOrDefaultAsync(x => x.Id == emprestimo.Id, cancellationToken);

        if (entity is null)
            throw new InvalidOperationException($"Empréstimo {emprestimo.Id} não encontrado para atualização.");

        EmprestimoMapper.UpdateEntity(emprestimo, entity);
    }
}