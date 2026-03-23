using BibliotecaComunitaria.Application.Abstractions;
using BibliotecaComunitaria.Domain.Entities;
using BibliotecaComunitaria.Domain.Repositories;

namespace BibliotecaComunitaria.Application.Commands.CriarLivro;

public class CriarLivroHandler
{
    private readonly ILivroRepository _livroRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILivroReadModelWriter _livroReadModelWriter;

    public CriarLivroHandler(
        ILivroRepository livroRepository,
        IUnitOfWork unitOfWork,
        ILivroReadModelWriter livroReadModelWriter)
    {
        _livroRepository = livroRepository;
        _unitOfWork = unitOfWork;
        _livroReadModelWriter = livroReadModelWriter;
    }

    public async Task<Guid> HandleAsync(CriarLivroCommand command, CancellationToken cancellationToken = default)
    {
        var livro = new Livro(
            Guid.NewGuid(),
            command.Titulo,
            command.Autor,
            command.AnoPublicacao,
            command.QuantidadeDisponivel);

        await _livroRepository.AdicionarAsync(livro, cancellationToken);
        await _unitOfWork.CommitAsync(cancellationToken);

        await _livroReadModelWriter.UpsertAsync(livro.Id, cancellationToken);

        return livro.Id;
    }
}