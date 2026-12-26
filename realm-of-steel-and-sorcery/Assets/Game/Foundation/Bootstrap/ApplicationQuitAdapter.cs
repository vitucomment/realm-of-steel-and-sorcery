using System;
using UnityEngine;

namespace Realm.Foundation.Bootstrap
{
    /// <summary>
    /// Liga o pedido de fechar da plataforma ao Encerrar (GDD 59, regra 15). Intercepta
    /// <c>Application.wantsToQuit</c>: enquanto a <see cref="ShutdownSequence"/> não libera, devolve falso e pede
    /// Encerrar à máquina. <see cref="Quit"/> libera e chama <c>Application.Quit</c>. Desinscreve no Dispose.
    /// </summary>
    public sealed class ApplicationQuitAdapter : IApplicationQuitter, IDisposable
    {
        private readonly bool _subscribed;
        private IGameState _state;
        private bool _allowed;

        /// <summary>Adaptador real, inscrito em <c>Application.wantsToQuit</c>.</summary>
        public ApplicationQuitAdapter() : this(subscribe: true) { }

        internal ApplicationQuitAdapter(bool subscribe)
        {
            _subscribed = subscribe;
            if (subscribe) Application.wantsToQuit += HandleWantsToQuit;
        }

        /// <summary>Quantas vezes o adaptador pediu à plataforma para fechar (testes).</summary>
        internal int QuitCalls { get; private set; }

        /// <summary>Liga a máquina depois da composição. Sem máquina, o fechar da plataforma passa direto.</summary>
        public void Attach(IGameState state) => _state = state;

        /// <inheritdoc/>
        public void Quit()
        {
            _allowed = true;
            QuitCalls++;
            if (_subscribed) Application.Quit();
        }

        /// <summary>Resposta ao <c>wantsToQuit</c>: verdadeiro só depois de <see cref="Quit"/>.</summary>
        internal bool HandleWantsToQuit()
        {
            if (_allowed || _state == null) return true;
            _state.RequestTransition(new TransitionRequest(TransitionReason.Quit));
            return false;
        }

        /// <summary>Desinscreve do evento estático da engine.</summary>
        public void Dispose()
        {
            if (_subscribed) Application.wantsToQuit -= HandleWantsToQuit;
        }
    }
}
