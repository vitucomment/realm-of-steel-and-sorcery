using System;
using Realm.Foundation.Abstractions;

namespace Realm.Core.Damage
{
    /// <summary>
    /// Lote de acertos do passo (ADR-001): <see cref="Submit"/> copia para um array pré-alocado, <see cref="ResolveBatch"/>
    /// ordena pela chave total e percorre os estágios na ordem fixa, e o contador volta a zero. Sem <c>List&lt;T&gt;</c>.
    /// Esta versão cobre a ordem; invencibilidade, dano e a tabela de pulos chegam nas stories seguintes.
    /// </summary>
    public sealed class HitBatchResolver : IHitPacketSink
    {
        private readonly HitPacket[] _packets;
        private readonly HitResult[] _results;
        private readonly HitOrderComparer _order = new HitOrderComparer();
        private readonly IActionArbiter _arbiter;
        private readonly IDefenseStage _defense;
        private readonly IPostureStage _posture;
        private readonly IStatusEffectStage _status;
        private readonly IImpactStage _impact;
        private readonly DamageStage _damage;
        private int _count;

        /// <summary>
        /// Cria o lote. O árbitro responde o estágio 1 (invencibilidade, ADR-009, só leitura). O estágio de efeitos é
        /// opcional (VS); os outros três são obrigatórios.
        /// </summary>
        public HitBatchResolver(int capacity, IActionArbiter arbiter, IDefenseStage defense, IPostureStage posture, IStatusEffectStage status, IImpactStage impact)
            : this(capacity, arbiter, defense, null, posture, status, impact)
        {
        }

        /// <summary>Cria o resolvedor com o estágio 3 (dano, story dano-008). Com <paramref name="damage"/> nulo o dano fica 0.</summary>
        public HitBatchResolver(int capacity, IActionArbiter arbiter, IDefenseStage defense, DamageStage damage,
            IPostureStage posture, IStatusEffectStage status, IImpactStage impact)
        {
            _damage = damage;
            if (capacity <= 0) throw new ArgumentOutOfRangeException(nameof(capacity));
            _arbiter = arbiter ?? throw new ArgumentNullException(nameof(arbiter));
            _defense = defense ?? throw new ArgumentNullException(nameof(defense));
            _posture = posture ?? throw new ArgumentNullException(nameof(posture));
            _status = status;
            _impact = impact ?? throw new ArgumentNullException(nameof(impact));
            _packets = new HitPacket[capacity];
            _results = new HitResult[capacity];
        }

        /// <summary>Pacotes aguardando o próximo <see cref="ResolveBatch"/>.</summary>
        public int Pending => _count;

        /// <summary>Pacotes recusados por capacidade desde a criação (o tratamento é da story 021).</summary>
        public int Overflowed { get; private set; }

        /// <summary>Resultados do último lote, na ordem de resolução.</summary>
        public ReadOnlySpan<HitResult> LastResults => new ReadOnlySpan<HitResult>(_results, 0, LastCount);

        /// <summary>Quantos pacotes o último lote resolveu.</summary>
        public int LastCount { get; private set; }

        /// <inheritdoc/>
        public void Submit(in HitPacket packet)
        {
            if (_count == _packets.Length) { Overflowed++; return; }
            _packets[_count++] = packet;
        }

        /// <summary>Ordena e resolve o lote do passo; ao fim, o contador volta a zero.</summary>
        public void ResolveBatch()
        {
            int count = _count;
            if (count > 1) Array.Sort(_packets, 0, count, _order);
            for (int i = 0; i < count; i++) _results[i] = Resolve(in _packets[i]);
            LastCount = count;
            _count = 0;
        }

        private HitResult Resolve(in HitPacket packet)
        {
            // Tabela de pulos (ADR-001): sem_defesa pula 1 e 2; imbloqueável pula só 2 (a esquiva ainda funciona).
            bool noDefense = packet.Has(HitPacketFlags.NoDefense);

            // Estágio 1: uma consulta por acerto; invencível encerra sem chamar 2 a 6 (o acerto ainda conta como consumido).
            if (!noDefense && _arbiter.IsInvulnerable(packet.Target))
                return new HitResult(default, default, default, default, 0, default, HitResultFlags.Invulnerable);

            HitResult soFar = default;
            DefenseOutcome defense = DefenseOutcome.NoDefense;
            if (!noDefense && !packet.Has(HitPacketFlags.Unblockable)
                && _defense.Resolve(in packet, in soFar, out defense) == StageVerdict.Stop)
                return new HitResult(in defense, default, default, default, 0, default, HitResultFlags.None);

            // Estágio 3: F1 com os atributos lidos agora; a vida é escrita por IResourceWriter.Alter (ADR-001, ADR-008).
            int damage = 0;
            DamageTerms terms = default;
            if (_damage != null) damage = _damage.Resolve(in packet, in defense, out terms, out _);
            soFar = new HitResult(in defense, default, default, default, damage, in terms, HitResultFlags.None);

            if (_posture.Resolve(in packet, in soFar, out PostureOutcome posture) == StageVerdict.Stop)
                return new HitResult(in defense, in posture, default, default, damage, in terms, HitResultFlags.None);
            soFar = new HitResult(in defense, in posture, default, default, damage, in terms, HitResultFlags.None);

            StatusOutcome status = default;
            if (_status != null && _status.Resolve(in packet, in soFar, out status) == StageVerdict.Stop)
                return new HitResult(in defense, in posture, in status, default, damage, in terms, HitResultFlags.None);
            soFar = new HitResult(in defense, in posture, in status, default, damage, in terms, HitResultFlags.None);

            _impact.Resolve(in packet, in soFar, out ImpactOutcome impact);
            return new HitResult(in defense, in posture, in status, in impact, damage, in terms, HitResultFlags.None);
        }
    }
}
