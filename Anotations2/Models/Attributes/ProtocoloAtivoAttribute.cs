using System.ComponentModel.DataAnnotations;

namespace Anotations2.Models.Attributes;

public class ProtocoloAtivoAttribute : ValidationAttribute
{
    protected override ValidationResult IsValid(object value, ValidationContext validationContext)
    {
        var codigo = value as string;

        if (string.IsNullOrEmpty(codigo))
            return new ValidationResult("O código do protocolo é obrigatório.");

        if (!codigo.StartsWith("BIO"))
            return new ValidationResult("Apenas protocolos com prefixo BIO são permitidos.");

        return ValidationResult.Success;
    }
}