using Fluid;
using Fluid.Ast;
using Fluid.Values;
using Microsoft.Extensions.DependencyInjection;
using System.Text.Encodings.Web;
using AlbusKavaliro.TempMaiSe.Models;

namespace AlbusKavaliro.TempMaiSe.Mailer;

public static class PartialTag
{
    public static async ValueTask<Completion> WriteToAsync(
        Expression value,
        IFluidOutput output,
        TextEncoder encoder,
        TemplateContext context)
    {
        ArgumentNullException.ThrowIfNull(value);
        ArgumentNullException.ThrowIfNull(output);
        ArgumentNullException.ThrowIfNull(encoder);
        ArgumentNullException.ThrowIfNull(context);

        FluidValue fluidValue = await value.EvaluateAsync(context).ConfigureAwait(false);
        string? fluidStringValue = fluidValue.ToStringValue(context);
        if (string.IsNullOrWhiteSpace(fluidStringValue))
        {
            return Completion.Normal;
        }

        if (!context.AmbientValues.TryGetValue(Constants.ServiceProvider, out IServiceProvider? serviceProvider) || serviceProvider is null)
        {
            return Completion.Normal;
        }

        if (await serviceProvider.GetRequiredService<IPartialRepository>().GetPartialAsync(fluidStringValue).ConfigureAwait(false) is not PartialTemplate partial)
        {
            throw new ArgumentException($"Partial '{value}' not found.");
        }

        // Add partials inline attachments to the context
        MapInlineAttachments(context, partial.InlineAttachments);

        FluidParser fluidParser = serviceProvider.GetRequiredService<FluidParser>();
        string partialTemplateString = (context.GetValue(Constants.IsHtml) is BooleanValue isHtml && isHtml.ToBooleanValue(context)
            ? partial.HtmlTemplate
            : partial.PlainTextTemplate)
            ?? throw new ArgumentException($"Partial '{fluidStringValue}' does not contain a template for the requested format.");
        IFluidTemplate partialTemplate = fluidParser.Parse(partialTemplateString);
        await partialTemplate.RenderAsync(output, encoder, context).ConfigureAwait(false);

        return Completion.Normal;
    }

    private static void MapInlineAttachments(TemplateContext context, IEnumerable<Attachment> attachments)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(attachments);

        if (!context.AmbientValues.TryGetValue(Constants.Extensibility, out IFluidExtensibility? extensibility))
        {
            return;
        }

        foreach (Attachment attachment in attachments)
        {
            _ = extensibility!.AddInlineAttachment(attachment.FileName, attachment.Data, attachment.MediaType);
        }
    }
}
