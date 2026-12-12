using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;

namespace AlbusKavaliro.TempMaiSe.Models;

[SuppressMessage("Naming", "CA1716:Identifiers should not match keywords", Justification = "Partial is the established public API name for a partial template.")]
public class Partial
{
    public required int Id { get; set; }

    public required string Key { get; set; }

    public string? HtmlTemplate { get; set; }

    public string? PlainTextTemplate { get; set; }

    public Collection<Attachment> InlineAttachments { get; } = [];
}
