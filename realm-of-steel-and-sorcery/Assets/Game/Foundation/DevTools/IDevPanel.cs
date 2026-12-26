namespace Realm.Foundation.DevTools
{
    /// <summary>Painel de um módulo. Lê só enquanto aberto, no LateUpdate (fora da simulação). ADR-007 Key Interfaces.</summary>
    public interface IDevPanel
    {
        /// <summary>Identificador estável do painel, como "atores".</summary>
        string Id { get; }

        /// <summary>Desenha o painel no quadro.</summary>
        void Draw(in DevDrawContext ctx);
    }

    /// <summary>
    /// O que o núcleo entrega a um painel ao desenhar. Mínimo nesta versão (quadro e tempo de interface); a
    /// sobreposição e a área de desenho entram com as stories de painel do épico debug.
    /// </summary>
    public readonly struct DevDrawContext
    {
        /// <summary>Cria o contexto.</summary>
        public DevDrawContext(int frame, double uiTime)
        {
            Frame = frame;
            UiTime = uiTime;
        }

        /// <summary>Quadro de render.</summary>
        public int Frame { get; }

        /// <summary>Tempo real de interface, em segundos.</summary>
        public double UiTime { get; }
    }
}
