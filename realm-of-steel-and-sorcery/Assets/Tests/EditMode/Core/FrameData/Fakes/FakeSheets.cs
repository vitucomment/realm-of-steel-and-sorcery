using System.Collections.Generic;
using Realm.Core.FrameData;
using Realm.Foundation.Abstractions;
using Realm.Shared;

namespace Realm.Tests.EditMode.Core.FrameData.Fakes
{
    internal sealed class NoLinksResolver : IActionIdResolver
    {
        public bool TryResolve(string actionId, out ActionId id) { id = default; return false; }
    }

    internal sealed class NullDiagnostics : IDiagnosticSink
    {
        public void Report(DiagnosticCode code, ActorId actor, int detail) { }
    }

    /// <summary>Tabela de fichas montada pelo FrameSheetBuilder real.</summary>
    internal sealed class FakeSheetTable : IActionSheetTable
    {
        private readonly Dictionary<ActionId, ActionFrameSheet> _sheets = new Dictionary<ActionId, ActionFrameSheet>();
        private readonly FrameSheetBuilder _builder = new FrameSheetBuilder(new NoLinksResolver(), new NullDiagnostics());

        internal FakeSheetTable Add(ActionId id, ActionFrameData data)
        {
            _sheets[id] = _builder.Build(data, new DefHandle(id.Index + 1));
            return this;
        }

        public ActionFrameSheet Get(ActionId action) => _sheets.TryGetValue(action, out ActionFrameSheet sheet) ? sheet : null;
    }
}
