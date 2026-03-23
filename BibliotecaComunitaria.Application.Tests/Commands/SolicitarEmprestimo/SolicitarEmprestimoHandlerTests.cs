using BibliotecaComunitaria.Application.Abstractions;
using BibliotecaComunitaria.Application.Commands.SolicitarEmprestimo;
using BibliotecaComunitaria.Domain.Entities;
using BibliotecaComunitaria.Domain.Exceptions;
using BibliotecaComunitaria.Domain.Repositories;
using FluentAssertions;
using Moq;

namespace BibliotecaComunitaria.Application.Tests.Commands.SolicitarEmprestimo;

public class SolicitarEmprestimoHandlerTests
{
    [Fact]
    public async Task Deve_Solicitar_Emprestimo_Com_Sucesso()
    {
        // Arrange
        var livro = new Livro(
            Guid.NewGuid(),
            "Sítio do Pica Pau Amarelo",
            "Monteiro Lobato",
            1936,
            2);

        var livroRepositoryMock = new Mock<ILivroRepository>();
        var emprestimoRepositoryMock = new Mock<IEmprestimoRepository>();
        var unitOfWorkMock = new Mock<IUnitOfWork>();
        var livroReadModelWriterMock = new Mock<ILivroReadModelWriter>();
        var emprestimoReadModelWriterMock = new Mock<IEmprestimoReadModelWriter>();

        livroRepositoryMock
            .Setup(x => x.ObterPorIdAsync(livro.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(livro);

        var handler = new SolicitarEmprestimoHandler(
            livroRepositoryMock.Object,
            emprestimoRepositoryMock.Object,
            unitOfWorkMock.Object,
            livroReadModelWriterMock.Object,
            emprestimoReadModelWriterMock.Object);

        var command = new SolicitarEmprestimoCommand(livro.Id);

        // Act
        var emprestimoId = await handler.HandleAsync(command);

        // Assert
        emprestimoId.Should().NotBe(Guid.Empty);
        livro.QuantidadeDisponivel.Should().Be(1);

        emprestimoRepositoryMock.Verify(x =>
            x.AdicionarAsync(It.IsAny<Emprestimo>(), It.IsAny<CancellationToken>()),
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
            x.UpsertAsync(emprestimoId, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task Deve_Lancar_Excecao_Quando_Livro_Nao_Existe()
    {
        // Arrange
        var livroRepositoryMock = new Mock<ILivroRepository>();
        var emprestimoRepositoryMock = new Mock<IEmprestimoRepository>();
        var unitOfWorkMock = new Mock<IUnitOfWork>();
        var livroReadModelWriterMock = new Mock<ILivroReadModelWriter>();
        var emprestimoReadModelWriterMock = new Mock<IEmprestimoReadModelWriter>();

        livroRepositoryMock
            .Setup(x => x.ObterPorIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Livro?)null);

        var handler = new SolicitarEmprestimoHandler(
            livroRepositoryMock.Object,
            emprestimoRepositoryMock.Object,
            unitOfWorkMock.Object,
            livroReadModelWriterMock.Object,
            emprestimoReadModelWriterMock.Object);

        // Act
        var act = async () => await handler.HandleAsync(
            new SolicitarEmprestimoCommand(Guid.NewGuid()));

        // Assert
        await act.Should().ThrowAsync<KeyNotFoundException>()
            .WithMessage("Livro não encontrado.");
    }

    [Fact]
    public async Task Deve_Lancar_Excecao_Quando_Livro_Nao_Tem_Estoque()
    {
        // Arrange
        var livro = new Livro(
            Guid.NewGuid(),
            "Sítio do Pica Pau Amarelo",
            "Monteiro Lobato",
            1936,
            0);

        var livroRepositoryMock = new Mock<ILivroRepository>();
        var emprestimoRepositoryMock = new Mock<IEmprestimoRepository>();
        var unitOfWorkMock = new Mock<IUnitOfWork>();
        var livroReadModelWriterMock = new Mock<ILivroReadModelWriter>();
        var emprestimoReadModelWriterMock = new Mock<IEmprestimoReadModelWriter>();

        livroRepositoryMock
            .Setup(x => x.ObterPorIdAsync(livro.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(livro);

        var handler = new SolicitarEmprestimoHandler(
            livroRepositoryMock.Object,
            emprestimoRepositoryMock.Object,
            unitOfWorkMock.Object,
            livroReadModelWriterMock.Object,
            emprestimoReadModelWriterMock.Object);

        // Act
        var act = async () => await handler.HandleAsync(
            new SolicitarEmprestimoCommand(livro.Id));

        // Assert
        await act.Should().ThrowAsync<DomainException>()
            .WithMessage("Não há exemplares disponíveis para empréstimo.");
    }
}