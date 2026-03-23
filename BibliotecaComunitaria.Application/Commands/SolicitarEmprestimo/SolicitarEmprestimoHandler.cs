using BibliotecaComunitaria.Application.Abstractions;
using BibliotecaComunitaria.Domain.Entities;
using BibliotecaComunitaria.Domain.Exceptions;
using BibliotecaComunitaria.Domain.Repositories;

namespace BibliotecaComunitaria.Application.Commands.SolicitarEmprestimo;

public class SolicitarEmprestimoHandler
{
    private readonly ILivroRepository _livroRepository;
    private readonly IEmprestimoRepository _emprestimoRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILivroReadModelWriter _livroReadModelWriter;
    private readonly IEmprestimoReadModelWriter _emprestimoReadModelWriter;

    public SolicitarEmprestimoHandler(
        ILivroRepository livroRepository,
        IEmprestimoRepository emprestimoRepository,
        IUnitOfWork unitOfWork,
        ILivroReadModelWriter livroReadModelWriter,
        IEmprestimoReadModelWriter emprestimoReadModelWriter)
    {
        _livroRepository = livroRepository;
        _emprestimoRepository = emprestimoRepository;
        _unitOfWork = unitOfWork;
        _livroReadModelWriter = livroReadModelWriter;
        _emprestimoReadModelWriter = emprestimoReadModelWriter;
    }

    public async Task<Guid> HandleAsync(SolicitarEmprestimoCommand command, CancellationToken cancellationToken = default)
    {
        try
        {
            var livro = await _livroRepository.ObterPorIdAsync(command.LivroId, cancellationToken);

            if (livro is null)
                throw new KeyNotFoundException("Livro não encontrado.");

            livro.EmprestarExemplar();

            var emprestimo = new Emprestimo(
                Guid.NewGuid(),
                livro.Id,
                DateTime.UtcNow);

            await _emprestimoRepository.AdicionarAsync(emprestimo, cancellationToken);
            await _livroRepository.AtualizarAsync(livro, cancellationToken);

            await _unitOfWork.CommitAsync(cancellationToken);

            await _livroReadModelWriter.UpsertAsync(livro.Id, cancellationToken);
            await _emprestimoReadModelWriter.UpsertAsync(emprestimo.Id, cancellationToken);

            return emprestimo.Id;

        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }   
    }
}