using BibliotecaComunitaria.Application.Abstractions;
using BibliotecaComunitaria.Application.DTOs;

namespace BibliotecaComunitaria.Application.Queries.ListarEmprestimos;

public class ListarEmprestimosHandler
{
    private readonly IEmprestimoReadRepository _emprestimoReadRepository;

    public ListarEmprestimosHandler(IEmprestimoReadRepository emprestimoReadRepository)
    {
        _emprestimoReadRepository = emprestimoReadRepository;
    }

    public Task<IReadOnlyCollection<EmprestimoDto>> HandleAsync(CancellationToken cancellationToken = default)
    {
        return _emprestimoReadRepository.ListarAsync(cancellationToken);
    }
}