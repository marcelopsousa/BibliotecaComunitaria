using BibliotecaComunitaria.Application.DTOs;

namespace BibliotecaComunitaria.Application.Abstractions;

public interface IEmprestimoReadRepository
{
    Task<IReadOnlyCollection<EmprestimoDto>> ListarAsync(CancellationToken cancellationToken = default);
}