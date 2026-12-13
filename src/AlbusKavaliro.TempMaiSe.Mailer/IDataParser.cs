using System.Diagnostics.CodeAnalysis;
using Newtonsoft.Json.Schema;

namespace AlbusKavaliro.TempMaiSe.Mailer;

public interface IDataParser
{
    /// <summary>
    /// Parses the given data stream with the given JSON schema.
    /// </summary>
    /// <param name="jsonSchema">The JSON schema for mailing data.</param>
    /// <param name="data">The actual data to apply to the template.</param>
    /// <param name="cancellationToken">A cancellation token that can be used to abort parsing.</param>
    /// <returns>
    /// Either an instance of <see cref="MailInformation"/> representing the
    /// deserialized mail data, or a list of <see cref="ValidationError"/>, if
    /// any problems occur during parsing of the data.
    /// </returns>
    Task<ParseResult> ParseAsync(string jsonSchema, Stream data, CancellationToken cancellationToken = default);
}

public readonly union ParseResult(MailInformation, IReadOnlyList<ValidationError>) : IEquatable<ParseResult>
{
    /// <inheritdoc />
    public override bool Equals(object? obj) => obj is ParseResult other && Equals(other);

    /// <summary>
    /// Determines whether this parse result is equal to <paramref name="other"/>.
    /// </summary>
    public bool Equals(ParseResult other) => Equals(Value, other.Value);

    /// <inheritdoc />
    public override int GetHashCode() => Value?.GetHashCode() ?? 0;

    public static bool operator ==(ParseResult left, ParseResult right) => left.Equals(right);

    public static bool operator !=(ParseResult left, ParseResult right) => !left.Equals(right);

    public bool Evaluate([NotNullWhen(true)] out MailInformation? mailInformation, [NotNullWhen(false)] out IReadOnlyList<ValidationError>? validationErrors)
    {
        switch (Value)
        {
            case MailInformation mi:
                mailInformation = mi;
                validationErrors = null;
                return true;

            case IReadOnlyList<ValidationError> ve:
                mailInformation = null;
                validationErrors = ve;
                return false;

            default:
                throw new InvalidOperationException("Unexpected parse result type.");
        }
    }
}
