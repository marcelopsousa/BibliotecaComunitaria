using BibliotecaComunitaria.Application.Commands.CriarLivro;
using BibliotecaComunitaria.Application.Queries.ListarLivros;
using BibliotecaComunitaria.Application.Queries.ObterLivroPorId;
using Microsoft.AspNetCore.Mvc;

namespace BibliotecaComunitaria.API.Controllers;

[ApiController]
[Route("api/livros")]
public class LivrosController : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Criar(
        [FromBody] CriarLivroCommand command,
        [FromServices] CriarLivroHandler handler,
        CancellationToken cancellationToken)
    {
        var id = await handler.HandleAsync(command, cancellationToken);
        return CreatedAtAction(nameof(ObterPorId), new { id }, new { id });
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> ObterPorId(
        Guid id,
        [FromServices] ObterLivroPorIdHandler handler,
        CancellationToken cancellationToken)
    {
        var livro = await handler.HandleAsync(id, cancellationToken);

        if (livro is null)
            return NotFound();

        return Ok(livro);
    }

    [HttpGet]
    public async Task<IActionResult> Listar(
        [FromServices] ListarLivrosHandler handler,
        CancellationToken cancellationToken)
    {
        var livros = await handler.HandleAsync(cancellationToken);
        return Ok(livros);
    }
}