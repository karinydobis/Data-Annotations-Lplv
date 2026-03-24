using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace Anotations2.Models.Attributes;

public class Cid10ValidadorAttribute : ValidationAttribute
{
    protected override ValidationResult IsValid(object value, ValidationContext validationContext)
    {
        var cid = value as string;

        if (string.IsNullOrEmpty(cid))
            return new ValidationResult("O código CID-10 é obrigatório.");

        if (!Regex.IsMatch(cid, @"^[A-Z]\d{2}\.\d$"))
            return new ValidationResult("Formato inválido. Ex: E11.9");

        return ValidationResult.Success;
    }
}