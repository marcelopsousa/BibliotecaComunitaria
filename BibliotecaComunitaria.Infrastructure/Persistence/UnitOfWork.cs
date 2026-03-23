using BibliotecaComunitaria.Application.Abstractions;
using BibliotecaComunitaria.Infrastructure.Persistence.SqlServer;

namespace BibliotecaComunitaria.Infrastructure.Persistence;

public class UnitOfWork : IUnitOfWork
{
    private readonly BibliotecaSqlContext _context;

    public UnitOfWork(BibliotecaSqlContext context)
    {
        _context = context;
    }

    public async Task CommitAsync(CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}