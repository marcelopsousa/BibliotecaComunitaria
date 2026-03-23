using BibliotecaComunitaria.Domain.Entities;

namespace BibliotecaComunitaria.Domain.Repositories;

public interface IEmprestimoRepository
{
    Task<Emprestimo?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AdicionarAsync(Emprestimo emprestimo, CancellationToken cancellationToken = default);
    Task AtualizarAsync(Emprestimo emprestimo, CancellationToken cancellationToken = default);
}