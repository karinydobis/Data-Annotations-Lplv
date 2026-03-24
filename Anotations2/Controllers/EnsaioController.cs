using Microsoft.AspNetCore.Mvc;
using Anotations2.Models;
using System;

namespace Anotations2.Controllers;

public class EnsaioController : Controller
{
    public IActionResult Index()
    {
        var model = new AdmissaoEnsaioClinicoViewModel
        {
            CodigoProtocolo = "BIO-1234-AB",
            DataConsentimento = DateTime.Now,
            DataInicioTratamento = DateTime.Now.AddHours(50),
            PesoKg = 70,
            DoseMedicamentoMg = 30,
            CodigoCid10 = "E11.9",
            ContatoEmergencia = new ContatoViewModel
            {
                Nome = "Maria",
                Telefone = "+5569999999999"
            },
            MarcadoresEncontrados = new() { "AB12", "CD34" },
            AceitouTermosSigilo = true,
            HashProntuario = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes("teste"))
        };

        return View(model);
    }
}