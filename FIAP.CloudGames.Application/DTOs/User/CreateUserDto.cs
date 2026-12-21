using FIAP.CloudGames.Domain.ValueObjects;
using FIAP.CloudGames.Domain.Exceptions;
using System.ComponentModel.DataAnnotations;

namespace FIAP.CloudGames.Application.DTOs.User;

/// <summary>Dados para cadastrar um usuário.</summary>
/// <param name="Name" example="Maria Silva">Nome do usuário.</param>
/// <param name="Email" example="maria@email.com">E-mail de acesso. É único e gravado em letras minúsculas.</param>
/// <param name="Password" example="Senha@123">Senha com no mínimo 8 caracteres, com letras, números e caracteres especiais.</param>
public record CreateUserDto(
    string Name,
    string Email,
    string Password) : IValidatableObject
{
    public const string NameRequiredMessage = "O nome é obrigatório.";

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (string.IsNullOrWhiteSpace(Name))
            yield return new ValidationResult(NameRequiredMessage, [nameof(Name)]);

        var emailError = GetDomainError(() => EmailValueObject.IsValid(Email));
        if (emailError is not null)
            yield return new ValidationResult(emailError, [nameof(Email)]);

        var passwordError = GetDomainError(() => PasswordValueObject.IsValid(Password));
        if (passwordError is not null)
            yield return new ValidationResult(passwordError, [nameof(Password)]);
    }

    private static string? GetDomainError(Action validation)
    {
        try
        {
            validation();
            return null;
        }
        catch (DomainException exception)
        {
            return exception.Message;
        }
    }
}
