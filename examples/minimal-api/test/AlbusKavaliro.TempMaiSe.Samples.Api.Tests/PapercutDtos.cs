// DTOs mirroring the Papercut SMTP JSON API; they are instantiated by System.Text.Json.
#pragma warning disable CA1812 // Avoid uninstantiated internal classes

namespace AlbusKavaliro.TempMaiSe.Samples.Api.Tests;

internal sealed record PapercutMailAddress(string Name, string Address);
internal sealed record PapercutMessage(string Id, string? Subject, string? TextBody, string? HtmlBody,
                              List<PapercutMailAddress> From, List<PapercutMailAddress> To, List<PapercutMailAddress> Cc,
                              List<PapercutMailAddress> Bcc, List<PapercutMailAddress> Headers, List<PapercutMailSection> Sections);
internal sealed record PapercutMessageList(int TotalMessageCount, List<PapercutMessage> Messages);
internal sealed record PapercutMailSection(string? Id, string MediaType, string? FileName);
