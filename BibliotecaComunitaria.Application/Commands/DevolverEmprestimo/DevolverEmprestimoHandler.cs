using BibliotecaComunitaria.Application.Abstractions;
using BibliotecaComunitaria.Domain.Exceptions;
using BibliotecaComunitaria.Domain.Repositories;

namespace BibliotecaComunitaria.Application.Commands.DevolverEmprestimo;

public class DevolverEmprestimoHandler
{
    private readonly IEmprestimoRepository _emprestimoRepository;
    private readonly ILivroRepository _livroRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILivroReadModelWriter _livroReadModelWriter;
    private readonly IEmprestimoReadModelWriter _emprestimoReadModelWriter;

    public DevolverEmprestimoHandler(
        IEmprestimoRepository emprestimoRepository,
        ILivroRepository livroRepository,
        IUnitOfWork unitOfWork,
        ILivroReadModelWriter livroReadModelWriter,
        IEmprestimoReadModelWriter emprestimoReadModelWriter)
    {
        _emprestimoRepository = emprestimoRepository;
        _livroRepository = livroRepository;
        _unitOfWork = unitOfWork;
        _livroReadModelWriter = livroReadModelWriter;
        _emprestimoReadModelWriter = emprestimoReadModelWriter;
    }

    public async Task HandleAsync(DevolverEmprestimoCommand command, CancellationToken cancellationToken = default)
    {
        var emprestimo = await _emprestimoRepository.ObterPorIdAsync(command.EmprestimoId, cancellationToken);

        if (emprestimo is null)
            throw new KeyNotFoundException("Empréstimo não encontrado.");

        var livro = await _livroRepository.ObterPorIdAsync(emprestimo.LivroId, cancellationToken);

        if (livro is null)
            throw new KeyNotFoundException("Livro associado ao empréstimo não foi encontrado.");

        emprestimo.RegistrarDevolucao(DateTime.UtcNow);
        livro.DevolverExemplar();

        await _emprestimoRepository.AtualizarAsync(emprestimo, cancellationToken);
        await _livroRepository.AtualizarAsync(livro, cancellationToken);

        await _unitOfWork.CommitAsync(cancellationToken);

        await _livroReadModelWriter.UpsertAsync(livro.Id, cancellationToken);
        await _emprestimoReadModelWriter.UpsertAsync(emprestimo.Id, cancellationToken);
    }
}