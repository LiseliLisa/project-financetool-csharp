namespace Financetool.Core.Records;

public record UserPasswordData(
    int Id,
    string PasswordHash
    );