using Realm.Shared;

namespace Realm.Core.Damage
{
    /// <summary>Resposta de um estágio: seguir ou encerrar os seguintes.</summary>
    public enum StageVerdict
    {
        /// <summary>Segue para o próximo estágio.</summary>
        Continue,
        /// <summary>Encerra os estágios seguintes.</summary>
        Stop,
    }

    /// <summary>Estágio 2, defesa (13; no VS consulta o 23 por dentro). Nunca devolve Stop por parry.</summary>
    public interface IDefenseStage
    {
        /// <summary>Anota a defesa do alvo.</summary>
        StageVerdict Resolve(in HitPacket p, in HitResult soFar, out DefenseOutcome o);
    }

    /// <summary>Estágio 4, postura (16).</summary>
    public interface IPostureStage
    {
        /// <summary>Anota a postura aplicada.</summary>
        StageVerdict Resolve(in HitPacket p, in HitResult soFar, out PostureOutcome o);
    }

    /// <summary>Estágio 5, efeitos de estado (17, VS, opcional).</summary>
    public interface IStatusEffectStage
    {
        /// <summary>Anota os efeitos aplicados.</summary>
        StageVerdict Resolve(in HitPacket p, in HitResult soFar, out StatusOutcome o);
    }

    /// <summary>Estágio 6, impacto (18).</summary>
    public interface IImpactStage
    {
        /// <summary>Anota hit-stop, reação e empurrão.</summary>
        StageVerdict Resolve(in HitPacket p, in HitResult soFar, out ImpactOutcome o);
    }

    /// <summary>Entrada do lote: o Ataque (12) e a Magia (22) entregam pacotes aqui.</summary>
    public interface IHitPacketSink
    {
        /// <summary>Enfileira um pacote para a resolução do passo.</summary>
        void Submit(in HitPacket packet);
    }

    /// <summary>Piso de fase dos chefes (21 → 15).</summary>
    public interface IPhaseGuard
    {
        /// <summary>Arma o piso de vida do chefe.</summary>
        void Arm(ActorId boss, int lifeThreshold);

        /// <summary>Desarma o piso.</summary>
        void Disarm(ActorId boss);
    }

    /// <summary>Consulta do estado de vida mantido pelo 15.</summary>
    public interface IDamageQuery
    {
        /// <summary>Verdadeiro quando o ator está morto.</summary>
        bool IsDead(ActorId actor);
    }
}
