namespace MyBarber.Core.Auth;

/// <summary>Defines the asynchronous handling contract for an application command.</summary>
/// <typeparam name="TCommand">The command input type.</typeparam>
/// <typeparam name="TResult">The command result type.</typeparam>
public abstract class CommandHandler<TCommand, TResult>
    where TCommand : notnull
{
    /// <summary>Handles a command asynchronously.</summary>
    /// <param name="command">The command to handle.</param>
    /// <param name="cancellationToken">A token that can cancel the operation.</param>
    /// <returns>The result of handling the command.</returns>
    public abstract Task<TResult> HandleAsync(TCommand command, CancellationToken cancellationToken = default);
}
