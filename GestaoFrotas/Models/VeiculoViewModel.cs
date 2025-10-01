using System.ComponentModel.DataAnnotations;
using GestaoFrotas.Validators;

namespace GestaoFrotas.Models;

public class VeiculoViewModel
{
    [Required(ErrorMessage = "A placa é obrigatória.")]
    [RegularExpression(@"^[A-Z]{3}[0-9][A-Z][0-9]{2}$", 
        ErrorMessage = "A placa deve estar no padrão Mercosul: 3 letras, 1 número, 1 letra, 2 números (exemplo: ABC1D23).")]
    [PlacaUnica(ErrorMessage = "Esta placa já está cadastrada no sistema.")]
    [Display(Name = "Placa")]
    public string Placa { get; set; } = string.Empty;

    [Required(ErrorMessage = "O Renavam é obrigatório.")]
    [RegularExpression(@"^\d{11}$", ErrorMessage = "O Renavam deve ter 11 dígitos.")]
    [RenavamValido(ErrorMessage = "O Renavam informado é inválido.")]
    [Display(Name = "Renavam")]
    public string Renavam { get; set; } = string.Empty;

    [Required(ErrorMessage = "O Chassi é obrigatório.")]
    [RegularExpression(@"^[A-HJ-NPR-Z0-9]{17}$", 
        ErrorMessage = "O Chassi deve conter 17 caracteres alfanuméricos e não pode conter as letras I, O ou Q.")]
    [StringLength(17, MinimumLength = 17, ErrorMessage = "O Chassi deve ter exatamente 17 caracteres.")]
    [Display(Name = "Chassi")]
    public string Chassi { get; set; } = string.Empty;

    [Required(ErrorMessage = "O Ano de Fabricação é obrigatório.")]
    [Range(1980, 2025, ErrorMessage = "O Ano de Fabricação deve estar entre 1980 e o ano atual.")]
    [Display(Name = "Ano de Fabricação")]
    public int AnoFabricacao { get; set; }

    [Required(ErrorMessage = "O Ano do Modelo é obrigatório.")]
    [Range(1980, 2026, ErrorMessage = "O Ano do Modelo não pode ser maior que o ano atual + 1.")]
    [Display(Name = "Ano do Modelo")]
    public int AnoModelo { get; set; }

    [Required(ErrorMessage = "O Tipo de Combustível é obrigatório.")]
    [Display(Name = "Tipo de Combustível")]
    public TipoCombustivel TipoCombustivel { get; set; }

    [RequiredIf(nameof(AnoModelo), 2010, RequiredIfAttribute.ComparisonType.GreaterThan,
        ErrorMessage = "O Valor do Seguro é obrigatório para veículos com Ano do Modelo superior a 2010.")]
    [Range(500, double.MaxValue, ErrorMessage = "O Valor do Seguro deve ser no mínimo R$ 500,00.")]
    [Display(Name = "Valor do Seguro")]
    [DataType(DataType.Currency)]
    public decimal? ValorSeguro { get; set; }

    [Required(ErrorMessage = "O Nome do Proprietário é obrigatório.")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "O Nome do Proprietário deve ter entre 6 e 100 caracteres.")]
    [RegularExpression(@"^[a-zA-ZÀ-ÿ\s]+$", ErrorMessage = "O Nome do Proprietário deve conter apenas letras e espaços.")]
    [Display(Name = "Nome do Proprietário")]
    public string NomeProprietario { get; set; } = string.Empty;

    // Validação personalizada para garantir que AnoModelo >= AnoFabricacao
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (AnoModelo < AnoFabricacao)
        {
            yield return new ValidationResult(
                "O Ano do Modelo não pode ser menor que o Ano de Fabricação.",
                new[] { nameof(AnoModelo) }
            );
        }
    }
}

public enum TipoCombustivel
{
    [Display(Name = "Gasolina")]
    Gasolina,
    
    [Display(Name = "Diesel")]
    Diesel,
    
    [Display(Name = "Etanol")]
    Etanol,
    
    [Display(Name = "Flex")]
    Flex,
    
    [Display(Name = "Elétrico")]
    Eletrico,
    
    [Display(Name = "GNV")]
    GNV
}