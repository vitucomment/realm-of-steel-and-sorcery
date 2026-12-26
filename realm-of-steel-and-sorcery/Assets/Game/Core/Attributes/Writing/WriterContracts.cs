using System;
using Realm.Shared;

namespace Realm.Core.Attributes.Writing
{
    /// <summary>Escrita de recursos (vida, postura, vigor, mana). Referência restrita pela matriz de assemblies.</summary>
    public interface IResourceWriter
    {
        /// <summary>Limita a 0..máximo, aplica o piso de debug, enfileira ResourceChanged. Síncrono.</summary>
        ResourceChange Alter(ActorId actor, ResourceKey resource, float delta, SourceId source, ResourceWriteReason reason);

        /// <summary>Piso do recurso (modo deus). Só aceita <see cref="SourceId.Debug"/>.</summary>
        void SetFloor(ActorId actor, ResourceKey resource, float floor, SourceId source);
    }

    /// <summary>Escrita de modificadores; Equipamento, efeitos e conjuntos empurram para a ficha.</summary>
    public interface IModifierWriter
    {
        /// <summary>Substitui (key, source, op). Falso se a capacidade fixa estiver cheia (nada muda).</summary>
        bool Add(ActorId actor, in Modifier modifier);

        /// <summary>Tudo ou nada; só as tuplas novas contam contra a capacidade.</summary>
        bool AddRange(ActorId actor, ReadOnlySpan<Modifier> modifiers);

        /// <summary>Remove todos os modificadores da fonte.</summary>
        void RemoveSource(ActorId actor, SourceId source);
    }

    /// <summary>Escrita dos primários (VS: Experiência 28); reaplica a F2.</summary>
    public interface IPrimaryStatsWriter
    {
        /// <summary>Troca os primários do ator.</summary>
        void SetPrimaries(ActorId actor, in PrimaryStats primaries);
    }
}
