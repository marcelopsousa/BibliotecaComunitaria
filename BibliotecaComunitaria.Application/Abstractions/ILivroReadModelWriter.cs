namespace BibliotecaComunitaria.Application.Abstractions;

public interface ILivroReadModelWriter
{
    Task UpsertAsync(Guid livroId, CancellationToken cancellationToken = default);
}