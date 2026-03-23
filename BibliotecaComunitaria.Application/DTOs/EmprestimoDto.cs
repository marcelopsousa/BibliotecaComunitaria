namespace BibliotecaComunitaria.Application.DTOs;

public class EmprestimoDto
{
    public Guid Id { get; set; }
    public Guid LivroId { get; set; }
    public string LivroTitulo { get; set; } = string.Empty;
    public DateTime DataEmprestimo { get; set; }
    public DateTime? DataDevolucao { get; set; }
    public string Status { get; set; } = string.Empty;
}