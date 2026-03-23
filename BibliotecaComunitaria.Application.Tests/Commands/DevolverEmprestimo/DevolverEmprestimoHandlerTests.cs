using BibliotecaComunitaria.Application.Abstractions;
using BibliotecaComunitaria.Application.Commands.DevolverEmprestimo;
using BibliotecaComunitaria.Domain.Entities;
using BibliotecaComunitaria.Domain.Exceptions;
using BibliotecaComunitaria.Domain.Repositories;
using FluentAssertions;
using Moq;

namespace BibliotecaComunitaria.Application.Tests.Commands.DevolverEmprestimo;

public class DevolverEmprestimoHandlerTests
{
    [Fact]
    public async Task Deve_Devolver_Emprestimo_Com_Sucesso()
    {
        // Arrange
        var livro = new Livro(
            Guid.NewGuid(),
            "Sítio do Pica Pau Amarelo",
            "Monteiro Lobato",
            1936,
            0);

        var emprestimo = new Emprestimo(
            Guid.NewGuid(),
            livro.Id,
            DateTime.UtcNow);

        var emprestimoRepositoryMock = new Mock<IEmprestimoRepository>();
        var livroRepositoryMock = new Mock<ILivroRepository>();
        var unitOfWorkMock = new Mock<IUnitOfWork>();
        var livroReadModelWriterMock = new Mock<ILivroReadModelWriter>();
        var emprestimoReadModelWriterMock = new Mock<IEmprestimoReadModelWriter>();

        emprestimoRepositoryMock
            .Setup(x => x.ObterPorIdAsync(emprestimo.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(emprestimo);

        livroRepositoryMock
            .Setup(x => x.ObterPorIdAsync(livro.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(livro);

        var handler = new DevolverEmprestimoHandler(
            emprestimoRepositoryMock.Object,
            livroRepositoryMock.Object,
            unitOfWorkMock.Object,
            livroReadModelWriterMock.Object,
            emprestimoReadModelWriterMock.Object);

        // Act
        await handler.HandleAsync(new DevolverEmprestimoCommand(emprestimo.Id));

        // Assert
        livro.QuantidadeDisponivel.Should().Be(1);
        emprestimo.DataDevolucao.Should().NotBeNull();

        emprestimoRepositoryMock.Verify(x =>
            x.AtualizarAsync(emprestimo, It.IsAny<CancellationToken>()),
            Times.Once);

        livroRepositoryMock.Verify(x =>
            x.AtualizarAsync(livro, It.IsAny<CancellationToken>()),
            Times.Once);

        unitOfWorkMock.Verify(x =>
            x.CommitAsync(It.IsAny<CancellationToken>()),
            Times.Once);

        livroReadModelWriterMock.Verify(x =>
            x.UpsertAsync(livro.Id, It.IsAny<CancellationToken>()),
            Times.Once);

        emprestimoReadModelWriterMock.Verify(x =>
            x.UpsertAsync(emprestimo.Id, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task Deve_Lancar_Excecao_Quando_Emprestimo_Nao_Existe()
    {
        // Arrange
        var emprestimoRepositoryMock = new Mock<IEmprestimoRepository>();
        var livroRepositoryMock = new Mock<ILivroRepository>();
        var unitOfWorkMock = new Mock<IUnitOfWork>();
        var livroReadModelWriterMock = new Mock<ILivroReadModelWriter>();
        var emprestimoReadModelWriterMock = new Mock<IEmprestimoReadModelWriter>();

        emprestimoRepositoryMock
            .Setup(x => x.ObterPorIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Emprestimo?)null);

        var handler = new DevolverEmprestimoHandler(
            emprestimoRepositoryMock.Object,
            livroRepositoryMock.Object,
            unitOfWorkMock.Object,
            livroReadModelWriterMock.Object,
            emprestimoReadModelWriterMock.Object);

        // Act
        var act = async () => await handler.HandleAsync(
            new DevolverEmprestimoCommand(Guid.NewGuid()));

        // Assert
        await act.Should().ThrowAsync<KeyNotFoundException>()
            .WithMessage("Empréstimo não encontrado.");
    }

    [Fact]
    public async Task Deve_Lancar_Excecao_Quando_Emprestimo_Ja_Foi_Devolvido()
    {
        // Arrange
        var livro = new Livro(
            Guid.NewGuid(),
            "Sítio do Pica Pau Amarelo",
            "Monteiro Lobato",
            1936,
            0);

        var emprestimo = new Emprestimo(
            Guid.NewGuid(),
            livro.Id,
            DateTime.UtcNow);

        emprestimo.RegistrarDevolucao(DateTime.UtcNow);

        var emprestimoRepositoryMock = new Mock<IEmprestimoRepository>();
        var livroRepositoryMock = new Mock<ILivroRepository>();
        var unitOfWorkMock = new Mock<IUnitOfWork>();
        var livroReadModelWriterMock = new Mock<ILivroReadModelWriter>();
        var emprestimoReadModelWriterMock = new Mock<IEmprestimoReadModelWriter>();

        emprestimoRepositoryMock
            .Setup(x => x.ObterPorIdAsync(emprestimo.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(emprestimo);

        livroRepositoryMock
            .Setup(x => x.ObterPorIdAsync(livro.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(livro);

        var handler = new DevolverEmprestimoHandler(
            emprestimoRepositoryMock.Object,
            livroRepositoryMock.Object,
            unitOfWorkMock.Object,
            livroReadModelWriterMock.Object,
            emprestimoReadModelWriterMock.Object);

        // Act
        var act = async () => await handler.HandleAsync(
            new DevolverEmprestimoCommand(emprestimo.Id));

        // Assert
        await act.Should().ThrowAsync<DomainException>()
            .WithMessage("Este empréstimo já foi devolvido.");
    }
}