using Microsoft.EntityFrameworkCore;
using AlbusKavaliro.TempMaiSe.Models;

namespace AlbusKavaliro.TempMaiSe.Samples.Api;

internal class PartialRepository : IPartialRepository
{
    private readonly TemplateContext _context;

    public PartialRepository(TemplateContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        _context = context;
    }

    /// <inheritdoc />
    public Task<PartialTemplate?> GetPartialAsync(string key, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(key);

        return GetPartialImplAsync(key, cancellationToken);
    }

    private async Task<PartialTemplate?> GetPartialImplAsync(string key, CancellationToken cancellationToken)
        => await _context.Partials.SingleOrDefaultAsync(partial => partial.Key == key, cancellationToken).ConfigureAwait(false);
}
