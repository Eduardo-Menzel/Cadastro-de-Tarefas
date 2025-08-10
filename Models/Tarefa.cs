using System.ComponentModel.DataAnnotations;
using Cadastro_de_Tarefas.Models;

public class Tarefa
{
    public int Id { get; set; }

    [Required]
    public string Titulo { get; set; } = string.Empty;

    public string? Descricao { get; set; }

    [Required]
    public StatusTarefa Status { get; set; } = StatusTarefa.Pendente;
}