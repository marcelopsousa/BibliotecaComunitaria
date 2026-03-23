namespace BibliotecaComunitaria.Application.Abstractions;

public interface IEmprestimoReadModelWriter
{
    Task UpsertAsync(Guid emprestimoId, CancellationToken cancellationToken = default);
}