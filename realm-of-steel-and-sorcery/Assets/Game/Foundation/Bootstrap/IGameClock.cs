using System;

namespace Realm.Foundation.Bootstrap
{
    /// <summary>Tempo de simulação e de interface na thread principal (ADR-003 §3).</summary>
    /// <example><code>using var pause = clock.RequestPause(PauseReason.Menu);</code></example>
    public interface IGameClock
    {
        /// <summary>Segundos simulados pelos passos já executados.</summary>
        double GameTime { get; }

        /// <summary>Segundos reais, inclusive durante a pausa.</summary>
        double UiTime { get; }

        /// <summary>Escala F1 para o acumulador da simulação.</summary>
        float GameScale { get; }

        /// <summary>Há pelo menos um pedido de pausa aceito.</summary>
        bool IsPaused { get; }

        /// <summary>Enfileira uma pausa. Descartar o retorno cancela apenas este pedido.</summary>
        IDisposable RequestPause(PauseReason reason);

        /// <summary>Pede lentidão por segundos de jogo. Descartar o retorno encerra antes do prazo.</summary>
        IDisposable RequestSlowdown(float value, float gameSeconds);
    }
}
