namespace CarRental.Domain.Common;

/// <summary>
/// Thrown when an operation would violate a business rule of the domain model.
/// </summary>
public class DomainException(string message) : Exception(message);
