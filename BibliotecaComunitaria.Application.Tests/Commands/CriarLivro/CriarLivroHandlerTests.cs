using BibliotecaComunitaria.Application.Abstractions;
using BibliotecaComunitaria.Application.Commands.CriarLivro;
using BibliotecaComunitaria.Domain.Entities;
using BibliotecaComunitaria.Domain.Repositories;
using FluentAssertions;
using Moq;

namespace BibliotecaComunitaria.Application.Tests.Commands.CriarLivro;

public class CriarLivroHandlerTests
{
    [Fact]
    public async Task Deve_Criar_Livro_E_Projetar_ReadModel()
    {
        // Arrange
        var livroRepositoryMock = new Mock<ILivroRepository>();
        var unitOfWorkMock = new Mock<IUnitOfWork>();
        var livroReadModelWriterMock = new Mock<ILivroReadModelWriter>();

        var handler = new CriarLivroHandler(
            livroRepositoryMock.Object,
            unitOfWorkMock.Object,
            livroReadModelWriterMock.Object);

        var command = new CriarLivroCommand(
            "Sítio do Pica Pau Amarelo",
            "Monteiro Lobato",
            1936,
            5);

        // Act
        var id = await handler.HandleAsync(command);

        // Assert
        id.Should().NotBe(Guid.Empty);

        livroRepositoryMock.Verify(x =>
            x.AdicionarAsync(It.IsAny<Livro>(), It.IsAny<CancellationToken>()),
            Times.Once);

        unitOfWorkMock.Verify(x =>
            x.CommitAsync(It.IsAny<CancellationToken>()),
            Times.Once);

        livroReadModelWriterMock.Verify(x =>
            x.UpsertAsync(id, It.IsAny<CancellationToken>()),
            Times.Once);
    }
}