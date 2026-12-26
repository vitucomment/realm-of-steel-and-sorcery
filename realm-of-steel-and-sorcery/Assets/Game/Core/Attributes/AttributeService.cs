using System;
using Realm.Core.Attributes.Writing;
using Realm.Shared;

namespace Realm.Core.Attributes
{
    /// <summary>
    /// Serviço das fichas (ADR-008 §3). Interno e com implementação explícita: quem referencia só
    /// <c>Realm.Core.Attributes</c> não alcança a escrita. Esqueleto; o comportamento vem nas stories 003 em diante.
    /// </summary>
    internal sealed class AttributeService : IAttributeReader, IResourceReader, IResourceWriter, IModifierWriter, IPrimaryStatsWriter
    {
        float IAttributeReader.Get(ActorId actor, AttributeKey key) => throw Pending();
        AttributeFlags IAttributeReader.GetFlags(ActorId actor, AttributeKey key) => throw Pending();
        int IAttributeReader.GetBreakdown(ActorId actor, AttributeKey key, Span<ModifierView> destination) => throw Pending();
        float IAttributeReader.GetDamageTakenMultiplier(ActorId actor, ElementKey element) => throw Pending();
        ResourceValue IResourceReader.Get(ActorId actor, ResourceKey resource) => throw Pending();
        ResourceChange IResourceWriter.Alter(ActorId actor, ResourceKey resource, float delta, SourceId source, ResourceWriteReason reason) => throw Pending();
        void IResourceWriter.SetFloor(ActorId actor, ResourceKey resource, float floor, SourceId source) => throw Pending();
        bool IModifierWriter.Add(ActorId actor, in Modifier modifier) => throw Pending();
        bool IModifierWriter.AddRange(ActorId actor, ReadOnlySpan<Modifier> modifiers) => throw Pending();
        void IModifierWriter.RemoveSource(ActorId actor, SourceId source) => throw Pending();
        void IPrimaryStatsWriter.SetPrimaries(ActorId actor, in PrimaryStats primaries) => throw Pending();

        private static NotImplementedException Pending() => new NotImplementedException("Comportamento da ficha: stories atributos-003 em diante.");
    }
}
