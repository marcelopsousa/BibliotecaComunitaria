using BibliotecaComunitaria.Domain.Entities;
using BibliotecaComunitaria.Domain.Repositories;
using BibliotecaComunitaria.Infrastructure.Mappers;
using BibliotecaComunitaria.Infrastructure.Persistence.SqlServer;
using BibliotecaComunitaria.Infrastructure.Persistence.SqlServer.Entities;
using Microsoft.EntityFrameworkCore;

namespace BibliotecaComunitaria.Infrastructure.Repositories;

public class LivroRepository : ILivroRepository
{
    private readonly BibliotecaSqlContext _context;
    private readonly DbSet<LivroEntity> _dbSet;

    public LivroRepository(BibliotecaSqlContext context)
    {
        _context = context;
        _dbSet = _context.Set<LivroEntity>();
    }

    public async Task<Livro?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await _dbSet
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        if (entity is null)
            return null;

        return LivroMapper.ToDomain(entity);
    }

    public async Task AdicionarAsync(Livro livro, CancellationToken cancellationToken = default)
    {
        var entity = LivroMapper.ToEntity(livro);
        await _dbSet.AddAsync(entity, cancellationToken);
    }

    public async Task AtualizarAsync(Livro livro, CancellationToken cancellationToken = default)
    {
        var entity = await _dbSet
            .FirstOrDefaultAsync(x => x.Id == livro.Id, cancellationToken);

        if (entity is null)
            throw new InvalidOperationException($"Livro {livro.Id} não encontrado para atualização.");

        LivroMapper.UpdateEntity(livro, entity);
    }
}