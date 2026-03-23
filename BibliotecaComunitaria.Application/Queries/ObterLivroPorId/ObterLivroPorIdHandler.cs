using BibliotecaComunitaria.Application.Abstractions;
using BibliotecaComunitaria.Application.DTOs;

namespace BibliotecaComunitaria.Application.Queries.ObterLivroPorId;

public class ObterLivroPorIdHandler
{
    private readonly ILivroReadRepository _livroReadRepository;

    public ObterLivroPorIdHandler(ILivroReadRepository livroReadRepository)
    {
        _livroReadRepository = livroReadRepository;
    }

    public Task<LivroDto?> HandleAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return _livroReadRepository.ObterPorIdAsync(id, cancellationToken);
    }
}