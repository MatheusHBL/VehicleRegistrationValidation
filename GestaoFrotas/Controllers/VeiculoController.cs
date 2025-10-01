using Microsoft.AspNetCore.Mvc;
using GestaoFrotas.Models;
using GestaoFrotas.Validators;

namespace GestaoFrotas.Controllers;

public class VeiculoController : Controller
{
    // GET: Veiculo/Cadastrar
    [HttpGet]
    public IActionResult Cadastrar()
    {
        return View(new VeiculoViewModel());
    }

    // POST: Veiculo/Cadastrar
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Cadastrar(VeiculoViewModel model)
    {
        // Validação adicional: AnoModelo não pode ser menor que AnoFabricacao
        if (model.AnoModelo < model.AnoFabricacao)
        {
            ModelState.AddModelError(nameof(model.AnoModelo), 
                "O Ano do Modelo não pode ser menor que o Ano de Fabricação.");
        }

        // Valida manualmente os métodos de validação customizados do modelo
        var validationResults = model.Validate(new System.ComponentModel.DataAnnotations.ValidationContext(model));
        foreach (var validationResult in validationResults)
        {
            foreach (var memberName in validationResult.MemberNames)
            {
                ModelState.AddModelError(memberName, validationResult.ErrorMessage ?? "Erro de validação.");
            }
        }

        // Verifica se o modelo é válido
        if (!ModelState.IsValid)
        {
            // Retorna a view com os erros de validação
            return View(model);
        }

        try
        {
            // Normaliza a placa para maiúsculas
            model.Placa = model.Placa.ToUpper();

            // Simula o salvamento no banco de dados
            // Aqui você adicionaria a lógica para salvar no banco real
            PlacaUnicaAttribute.AdicionarPlaca(model.Placa);

            // Adiciona mensagem de sucesso no TempData
            TempData["Sucesso"] = $"Veículo {model.Placa} cadastrado com sucesso!";
            TempData["DetalhesVeiculo"] = $"{model.NomeProprietario} - {model.AnoFabricacao}/{model.AnoModelo}";

            // Redireciona para a página de sucesso
            return RedirectToAction(nameof(Sucesso));
        }
        catch (Exception ex)
        {
            // Em caso de erro, adiciona mensagem e retorna para o formulário
            ModelState.AddModelError(string.Empty, $"Erro ao cadastrar veículo: {ex.Message}");
            return View(model);
        }
    }

    // GET: Veiculo/Sucesso
    public IActionResult Sucesso()
    {
        // Se não houver mensagem de sucesso, redireciona para o cadastro
        if (TempData["Sucesso"] == null)
        {
            return RedirectToAction(nameof(Cadastrar));
        }

        return View();
    }
}