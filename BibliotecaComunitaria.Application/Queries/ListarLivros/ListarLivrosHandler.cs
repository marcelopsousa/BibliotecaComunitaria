using BibliotecaComunitaria.Application.Abstractions;
using BibliotecaComunitaria.Application.DTOs;

namespace BibliotecaComunitaria.Application.Queries.ListarLivros;

public class ListarLivrosHandler
{
    private readonly ILivroReadRepository _livroReadRepository;

    public ListarLivrosHandler(ILivroReadRepository livroReadRepository)
    {
        _livroReadRepository = livroReadRepository;
    }

    public Task<IReadOnlyCollection<LivroDto>> HandleAsync(CancellationToken cancellationToken = default)
    {
        return _livroReadRepository.ListarAsync(cancellationToken);
    }
}