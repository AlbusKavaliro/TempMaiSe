using System.Text.Encodings.Web;
using Fluid;
using Fluid.Ast;
using Fluid.Values;

namespace AlbusKavaliro.TempMaiSe.Mailer;

internal static class InlineImageTag
{
    public static async ValueTask<Completion> WriteToAsync(Expression value, IFluidOutput output, TextEncoder encoder, Fluid.TemplateContext context)
    {
        ArgumentNullException.ThrowIfNull(value);
        ArgumentNullException.ThrowIfNull(output);
        ArgumentNullException.ThrowIfNull(encoder);
        ArgumentNullException.ThrowIfNull(context);

        if (context.AmbientValues.TryGetValue(nameof(InlineAttachmentCollection), out InlineAttachmentCollection? inlineAttachments) is not true)
        {
            return Completion.Normal;
        }

        FluidValue fluidValue = await value.EvaluateAsync(context).ConfigureAwait(false);
        if (!inlineAttachments!.TryGetAttachmentByFileName(fluidValue.ToStringValue(context), out InlineAttachmentWithId? attachment))
        {
            return Completion.Normal;
        }

        output.Write($"cid:{attachment.Id}");
        return Completion.Normal;
    }
}
