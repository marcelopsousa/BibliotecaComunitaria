using BibliotecaComunitaria.Application.Commands.DevolverEmprestimo;
using BibliotecaComunitaria.Application.Commands.SolicitarEmprestimo;
using BibliotecaComunitaria.Application.Queries.ListarEmprestimos;
using Microsoft.AspNetCore.Mvc;

namespace BibliotecaComunitaria.API.Controllers;

[ApiController]
[Route("api/emprestimos")]
public class EmprestimosController : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Solicitar(
        [FromBody] SolicitarEmprestimoCommand command,
        [FromServices] SolicitarEmprestimoHandler handler,
        CancellationToken cancellationToken)
    {
        var id = await handler.HandleAsync(command, cancellationToken);
        return Created(string.Empty, new { id });
    }

    [HttpPatch("{id:guid}/devolucao")]
    public async Task<IActionResult> Devolver(
        Guid id,
        [FromServices] DevolverEmprestimoHandler handler,
        CancellationToken cancellationToken)
    {
        await handler.HandleAsync(new DevolverEmprestimoCommand(id), cancellationToken);
        return NoContent();
    }

    [HttpGet]
    public async Task<IActionResult> Listar(
        [FromServices] ListarEmprestimosHandler handler,
        CancellationToken cancellationToken)
    {
        var emprestimos = await handler.HandleAsync(cancellationToken);
        return Ok(emprestimos);
    }
}