namespace AssetPulse.Application.Common.Exceptions;

public sealed class NotFoundException(string entityName, Guid id) : Exception($"{entityName} with ID '{id}' was not found.")
{
}