using BibliotecaComunitaria.Domain.Entities;

namespace BibliotecaComunitaria.Domain.Repositories;

public interface ILivroRepository
{
    Task<Livro?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AdicionarAsync(Livro livro, CancellationToken cancellationToken = default);
    Task AtualizarAsync(Livro livro, CancellationToken cancellationToken = default);
}