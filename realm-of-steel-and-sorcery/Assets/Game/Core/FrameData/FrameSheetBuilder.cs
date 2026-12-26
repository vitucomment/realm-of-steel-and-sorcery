using System;
using Realm.Foundation.Abstractions;
using Realm.Shared;

namespace Realm.Core.FrameData
{
    /// <summary>Resolve o ID textual de uma ação para o <see cref="ActionId"/> denso (na montagem, nunca no passo).</summary>
    public interface IActionIdResolver
    {
        /// <summary>Falso quando o ID não existe.</summary>
        bool TryResolve(string actionId, out ActionId id);
    }

    /// <summary>
    /// Monta a <see cref="ActionFrameSheet"/> a partir do DTO (ADR-009 §2). Arrays dimensionados uma vez; ligação que não
    /// resolve é omitida e relatada (a validação da story 026 é que a transforma em erro).
    /// </summary>
    public sealed class FrameSheetBuilder
    {
        private readonly IActionIdResolver _resolver;
        private readonly IDiagnosticSink _diagnostics;

        /// <summary>Cria o construtor.</summary>
        public FrameSheetBuilder(IActionIdResolver resolver, IDiagnosticSink diagnostics)
        {
            _resolver = resolver ?? throw new ArgumentNullException(nameof(resolver));
            _diagnostics = diagnostics ?? throw new ArgumentNullException(nameof(diagnostics));
        }

        /// <summary>Monta a ficha. <paramref name="source"/> identifica a ação nos diagnósticos.</summary>
        public ActionFrameSheet Build(ActionFrameData data, DefHandle source)
        {
            if (data == null) throw new ArgumentNullException(nameof(data));
            FrameWindowData[] declared = data.windows ?? Array.Empty<FrameWindowData>();
            int kinds = ActionFrameSheet.Kinds;

            // Ordem: tipo, depois início; empate mantém a ordem de declaração (inserção estável).
            var order = new int[declared.Length];
            for (int i = 0; i < order.Length; i++)
            {
                int j = i;
                while (j > 0 && Precedes(declared[i], declared[order[j - 1]])) { order[j] = order[j - 1]; j--; }
                order[j] = i;
            }

            int resolvedLinks = 0;
            var targets = new ActionId[CountLinks(declared)];
            var resolved = new bool[targets.Length];
            int cursor = 0;
            foreach (int index in order)
            {
                foreach (ComboLinkData link in declared[index].links ?? Array.Empty<ComboLinkData>())
                {
                    if (link != null && _resolver.TryResolve(link.targetActionId, out ActionId id))
                    {
                        targets[cursor] = id;
                        resolved[cursor] = true;
                        resolvedLinks++;
                    }
                    else
                    {
                        _diagnostics.Report(DiagnosticCode.FrameDataLinkUnresolved, default, source.Value);
                    }
                    cursor++;
                }
            }

            var windows = new FrameWindow[declared.Length];
            var offsets = new int[kinds + 1];
            var links = new ComboLink[resolvedLinks];
            int linkOut = 0;
            cursor = 0;
            for (int n = 0; n < order.Length; n++)
            {
                FrameWindowData w = declared[order[n]];
                int linkStart = linkOut;
                foreach (ComboLinkData link in w.links ?? Array.Empty<ComboLinkData>())
                {
                    if (resolved[cursor]) links[linkOut++] = new ComboLink(link.category, targets[cursor]);
                    cursor++;
                }

                windows[n] = new FrameWindow(w.kind, w.start, w.end, Mask(w.categories), w.superArmorLevel, w.turnSpeed,
                    w.signal, w.mobilitySpeed, w.strikeShapeId ?? string.Empty, linkStart, linkOut - linkStart);
                offsets[(int)w.kind + 1]++;
            }

            for (int k = 0; k < kinds; k++) offsets[k + 1] += offsets[k];

            return new ActionFrameSheet(data.actionEnd, data.activeStart, data.activeEnd, data.category, data.forcedPriority,
                data.unblockable, data.parryable, windows, offsets, links);
        }

        private static bool Precedes(FrameWindowData a, FrameWindowData b) =>
            a.kind != b.kind ? a.kind < b.kind : a.start < b.start;

        private static int CountLinks(FrameWindowData[] windows)
        {
            int total = 0;
            foreach (FrameWindowData w in windows) total += w.links?.Length ?? 0;
            return total;
        }

        private static uint Mask(ActionCategory[] categories)
        {
            uint mask = 0;
            if (categories == null) return 0;
            foreach (ActionCategory c in categories) mask |= ActionFrameSheet.Bit(c);
            return mask;
        }
    }
}
