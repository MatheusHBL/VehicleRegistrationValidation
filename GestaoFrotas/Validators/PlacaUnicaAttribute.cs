using System.ComponentModel.DataAnnotations;

namespace GestaoFrotas.Validators;

public class PlacaUnicaAttribute : ValidationAttribute
{
    // Simula um banco de dados em memória com placas já cadastradas
    private static readonly List<string> PlacasCadastradas = new()
    {
        "ABC1D23",
        "XYZ9K87",
        "DEF2L45"
    };

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value == null || string.IsNullOrWhiteSpace(value.ToString()))
        {
            return ValidationResult.Success; // Required já valida isso
        }

        string placa = value.ToString()!.ToUpper();

        if (PlacasCadastradas.Contains(placa))
        {
            return new ValidationResult(ErrorMessage ?? "Esta placa já está cadastrada no sistema.");
        }

        return ValidationResult.Success;
    }

    // Método para adicionar placa após cadastro bem-sucedido
    public static void AdicionarPlaca(string placa)
    {
        if (!string.IsNullOrWhiteSpace(placa) && !PlacasCadastradas.Contains(placa.ToUpper()))
        {
            PlacasCadastradas.Add(placa.ToUpper());
        }
    }
}