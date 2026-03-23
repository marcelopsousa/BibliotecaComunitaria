namespace BibliotecaComunitaria.Application.Commands.CriarLivro;

public record CriarLivroCommand(
    string Titulo,
    string Autor,
    int AnoPublicacao,
    int QuantidadeDisponivel);