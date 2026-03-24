using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;
using Anotations2.Models.Attributes;

namespace Anotations2.Models;

public class AdmissaoEnsaioClinicoViewModel : IValidatableObject
{
    [Required(ErrorMessage = "Código do protocolo é obrigatório.")]
    [RegularExpression(@"^BIO-\d{4}-[A-Z]{2}$",
        ErrorMessage = "Formato inválido. Use BIO-1234-AB")]
    [ProtocoloAtivo]
    public string CodigoProtocolo { get; set; }

    [Required(ErrorMessage = "A data de consentimento é obrigatória.")]
    public DateTime DataConsentimento { get; set; }

    [Required(ErrorMessage = "A data de início do tratamento é obrigatória.")]
    public DateTime DataInicioTratamento { get; set; }

    [Required(ErrorMessage = "O peso é obrigatório.")]
    public decimal PesoKg { get; set; }

    [Required(ErrorMessage = "A dose do medicamento é obrigatória.")]
    public decimal DoseMedicamentoMg { get; set; }

    [Required(ErrorMessage = "O CID-10 é obrigatório.")]
    [Cid10Validador]
    public string CodigoCid10 { get; set; }

    public ContatoViewModel ContatoEmergencia { get; set; }

    [Required(ErrorMessage = "Os marcadores são obrigatórios.")]
    [MinLength(1, ErrorMessage = "Informe ao menos um marcador.")]
    [MaxLength(5, ErrorMessage = "Máximo de 5 marcadores.")]
    public List<string> MarcadoresEncontrados { get; set; }

    [Range(typeof(bool), "true", "true", ErrorMessage = "Você deve aceitar os termos.")]
    public bool AceitouTermosSigilo { get; set; }

    [Base64Validator]
    public string HashProntuario { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        // Regra 1: Data deve ter pelo menos 48h de diferença
        if (DataInicioTratamento < DataConsentimento.AddHours(48))
        {
            yield return new ValidationResult(
                "A data de início deve ser pelo menos 48h após o consentimento.",
                new[] { nameof(DataInicioTratamento) });
        }

        // Regra 2: Dose máxima baseada no peso
        var doseMaxima = PesoKg * 0.5m;

        if (DoseMedicamentoMg > doseMaxima)
        {
            yield return new ValidationResult(
                $"A dose de {DoseMedicamentoMg}mg é excessiva para o peso de {PesoKg}kg.",
                new[] { nameof(DoseMedicamentoMg) });
        }

        // Regra 3: Validar lista de marcadores
        if (MarcadoresEncontrados == null || MarcadoresEncontrados.Count == 0)
        {
            yield return new ValidationResult(
                "Informe ao menos um marcador.",
                new[] { nameof(MarcadoresEncontrados) });
        }
        else
        {
            foreach (var marcador in MarcadoresEncontrados)
            {
                if (!Regex.IsMatch(marcador, @"^[A-Za-z0-9]{4}$"))
                {
                    yield return new ValidationResult(
                        $"Marcador '{marcador}' inválido. Deve ter 4 caracteres alfanuméricos.",
                        new[] { nameof(MarcadoresEncontrados) });
                }
            }
        }

        // Regra 4: Contato de emergência obrigatório
        if (ContatoEmergencia == null)
        {
            yield return new ValidationResult(
                "Contato de emergência é obrigatório.",
                new[] { nameof(ContatoEmergencia) });
        }
    }
}