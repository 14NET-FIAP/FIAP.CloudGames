using FIAP.CloudGames.Domain.Exceptions;
using FIAP.CloudGames.Domain.ValueObjects;
using System.ComponentModel.DataAnnotations;

namespace FIAP.CloudGames.Application.DTOs.User;

/// <summary>Dados para atualizar um usuário. Campos omitidos ou nulos mantêm o valor atual; os enviados seguem as regras do cadastro.</summary>
/// <param name="Name" example="Maria Souza">Novo nome. Não pode ser vazio.</param>
/// <param name="Email" example="maria.souza@email.com">Novo e-mail. Não pode estar em uso por outro usuário.</param>
/// <param name="Password" example="NovaSenha@456">Nova senha, com as mesmas regras do cadastro.</param>
public record UpdateUserDto(
    string? Name,
    string? Email,
    string? Password) : IValidatableObject
{
    public const string EmptyNameMessage = "O nome não pode ser vazio.";

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Name is not null && string.IsNullOrWhiteSpace(Name))
            yield return new ValidationResult(EmptyNameMessage, [nameof(Name)]);

        if (Email is not null)
        {
            var emailError = GetDomainError(() => EmailValueObject.IsValid(Email));
            if (emailError is not null)
                yield return new ValidationResult(emailError, [nameof(Email)]);
        }

        if (Password is not null)
        {
            var passwordError = GetDomainError(() => PasswordValueObject.IsValid(Password));
            if (passwordError is not null)
                yield return new ValidationResult(passwordError, [nameof(Password)]);
        }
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
