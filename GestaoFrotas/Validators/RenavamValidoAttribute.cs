using System.ComponentModel.DataAnnotations;

namespace GestaoFrotas.Validators;

public class RenavamValidoAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value == null || string.IsNullOrWhiteSpace(value.ToString()))
        {
            return ValidationResult.Success; // Required já valida isso
        }

        string renavam = value.ToString()!;

        // Remove espaços e caracteres não numéricos
        renavam = new string(renavam.Where(char.IsDigit).ToArray());

        if (renavam.Length != 11)
        {
            return new ValidationResult(ErrorMessage ?? "O Renavam deve ter 11 dígitos.");
        }

        // Validação do dígito verificador do Renavam
        if (!ValidarDigitoVerificador(renavam))
        {
            return new ValidationResult(ErrorMessage ?? "O Renavam informado é inválido.");
        }

        return ValidationResult.Success;
    }

    private bool ValidarDigitoVerificador(string renavam)
    {
        // Sequência de multiplicação do Renavam
        string sequencia = "3298765432";
        
        int soma = 0;
        
        // Multiplica os 10 primeiros dígitos pela sequência
        for (int i = 0; i < 10; i++)
        {
            int digito = int.Parse(renavam[i].ToString());
            int multiplicador = int.Parse(sequencia[i].ToString());
            soma += digito * multiplicador;
        }

        // Calcula o dígito verificador
        int resto = soma % 11;
        int digitoVerificador = resto == 0 || resto == 1 ? 0 : 11 - resto;

        // Compara com o último dígito do Renavam
        int ultimoDigito = int.Parse(renavam[10].ToString());

        return digitoVerificador == ultimoDigito;
    }
}