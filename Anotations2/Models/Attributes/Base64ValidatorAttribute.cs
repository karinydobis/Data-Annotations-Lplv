using System;
using System.ComponentModel.DataAnnotations;

namespace Anotations2.Models.Attributes;

public class Base64ValidatorAttribute : ValidationAttribute
{
    protected override ValidationResult IsValid(object value, ValidationContext validationContext)
    {
        var texto = value as string;

        if (string.IsNullOrEmpty(texto))
            return new ValidationResult("O hash é obrigatório.");

        try
        {
            Convert.FromBase64String(texto);
            return ValidationResult.Success;
        }
        catch
        {
            return new ValidationResult("Valor não é um Base64 válido.");
        }
    }
}