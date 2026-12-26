namespace Realm.Foundation.Bootstrap
{
    /// <summary>
    /// Sistema da cena nova que precisa terminar algo antes do jogador ter controle (GDD 59, regra 13).
    /// O transicionador consulta <see cref="IsReady"/> a cada quadro. Ex.: <c>public bool IsReady =&gt; _spawned;</c>
    /// </summary>
    public interface IReadinessParticipant
    {
        /// <summary>Nome usado no log quando o participante não responde (bootstrap-019).</summary>
        string ParticipantName { get; }

        /// <summary>Verdadeiro quando o participante terminou.</summary>
        bool IsReady { get; }
    }
}
