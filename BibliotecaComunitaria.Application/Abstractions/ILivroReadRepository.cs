using BibliotecaComunitaria.Application.DTOs;

namespace BibliotecaComunitaria.Application.Abstractions;

public interface ILivroReadRepository
{
    Task<LivroDto?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<LivroDto>> ListarAsync(CancellationToken cancellationToken = default);
}