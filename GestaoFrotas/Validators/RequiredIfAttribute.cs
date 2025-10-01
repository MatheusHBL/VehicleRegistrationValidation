using System.ComponentModel.DataAnnotations;

namespace GestaoFrotas.Validators;

public class RequiredIfAttribute : ValidationAttribute
{
    private readonly string _propertyName;
    private readonly object _desiredValue;
    private readonly ComparisonType _comparisonType;

    public enum ComparisonType
    {
        Equals,
        NotEquals,
        GreaterThan,
        LessThan,
        GreaterThanOrEqual,
        LessThanOrEqual
    }

    public RequiredIfAttribute(string propertyName, object desiredValue, ComparisonType comparisonType = ComparisonType.Equals)
    {
        _propertyName = propertyName;
        _desiredValue = desiredValue;
        _comparisonType = comparisonType;
    }

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        var property = validationContext.ObjectType.GetProperty(_propertyName);
        
        if (property == null)
        {
            return new ValidationResult($"Propriedade {_propertyName} não encontrada.");
        }

        var propertyValue = property.GetValue(validationContext.ObjectInstance);

        bool conditionMet = false;

        // Verifica a condição baseada no tipo de comparação
        if (propertyValue != null && _desiredValue != null)
        {
            conditionMet = _comparisonType switch
            {
                ComparisonType.Equals => propertyValue.Equals(_desiredValue),
                ComparisonType.NotEquals => !propertyValue.Equals(_desiredValue),
                ComparisonType.GreaterThan => Comparer<object>.Default.Compare(propertyValue, _desiredValue) > 0,
                ComparisonType.LessThan => Comparer<object>.Default.Compare(propertyValue, _desiredValue) < 0,
                ComparisonType.GreaterThanOrEqual => Comparer<object>.Default.Compare(propertyValue, _desiredValue) >= 0,
                ComparisonType.LessThanOrEqual => Comparer<object>.Default.Compare(propertyValue, _desiredValue) <= 0,
                _ => false
            };
        }

        // Se a condição for atendida, o campo é obrigatório
        if (conditionMet)
        {
            if (value == null || (value is string str && string.IsNullOrWhiteSpace(str)))
            {
                return new ValidationResult(ErrorMessage ?? $"O campo {validationContext.DisplayName} é obrigatório quando {_propertyName} {GetComparisonText()} {_desiredValue}.");
            }
        }

        return ValidationResult.Success;
    }

    private string GetComparisonText()
    {
        return _comparisonType switch
        {
            ComparisonType.Equals => "é igual a",
            ComparisonType.NotEquals => "é diferente de",
            ComparisonType.GreaterThan => "é maior que",
            ComparisonType.LessThan => "é menor que",
            ComparisonType.GreaterThanOrEqual => "é maior ou igual a",
            ComparisonType.LessThanOrEqual => "é menor ou igual a",
            _ => ""
        };
    }
}