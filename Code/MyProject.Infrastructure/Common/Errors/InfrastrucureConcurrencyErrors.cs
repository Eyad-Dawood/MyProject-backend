namespace MyProject.Infrastructure.Common.Errors;

public static class InfrastrucureConcurrencyErrors
{
    private const string ClassName = "Infrastructure";

    static public readonly Error InvalidConcurrencyFormat = DomainCommonErrors.CustomValidation(
        ClassName,
        "InvalidConcurrencyFormat",
        "The provided concurrency token format is invalid.");

    static public readonly Error ConcurrencyTokenRequired = DomainCommonErrors.CustomValidation(
        ClassName,
        "ConcurrencyTokenRequired",
        "A concurrency token is required for this operation.");
}