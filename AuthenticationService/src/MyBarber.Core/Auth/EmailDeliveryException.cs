namespace MyBarber.Core.Auth;

/// <summary>Represents an expected failure while delivering a transactional email.</summary>
public sealed class EmailDeliveryException(string message, Exception innerException)
    : Exception(message, innerException);
