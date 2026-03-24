using System.ComponentModel.DataAnnotations;

namespace Anotations2.Models;

public class ContatoViewModel
{
    [Required(ErrorMessage = "Nome do contato é obrigatório.")]
    public string Nome { get; set; }

    [Required(ErrorMessage = "Telefone é obrigatório.")]
    [RegularExpression(@"^\+[1-9]\d{10,14}$",
        ErrorMessage = "Telefone deve estar no padrão E.164 (+5569999999999).")]
    public string Telefone { get; set; }
}