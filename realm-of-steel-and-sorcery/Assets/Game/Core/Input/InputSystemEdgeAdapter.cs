using System;
using UnityEngine.InputSystem;

namespace Realm.Core.Input
{
    /// <summary>
    /// Ponte Input System → <see cref="InputEdgeBuffer"/>: inscreve started/performed/canceled das ações de botão do mapa
    /// e grava com <c>ctx.time</c>. Ações de valor (movimento, órbita) ficam de fora: são lidas no passo.
    /// </summary>
    public sealed class InputSystemEdgeAdapter : IDisposable
    {
        private readonly InputEdgeBuffer _buffer;
        private readonly InputAction[] _actions;
        private readonly Action<InputAction.CallbackContext> _handler;
        private bool _disposed;

        /// <summary>Inscreve as ações de botão de <paramref name="map"/>; o índice gravado é a posição da ação no mapa.</summary>
        public InputSystemEdgeAdapter(InputActionMap map, InputEdgeBuffer buffer)
        {
            if (map == null) throw new ArgumentNullException(nameof(map));
            _buffer = buffer ?? throw new ArgumentNullException(nameof(buffer));
            _handler = OnCallback;
            _actions = new InputAction[map.actions.Count];
            for (int i = 0; i < _actions.Length; i++)
            {
                InputAction action = map.actions[i];
                if (action.type != InputActionType.Button) continue;
                _actions[i] = action;
                action.started += _handler;
                action.performed += _handler;
                action.canceled += _handler;
            }
        }

        private void OnCallback(InputAction.CallbackContext ctx)
        {
            int index = Array.IndexOf(_actions, ctx.action);
            if (index < 0) return;
            _buffer.Record(index, ToPhase(ctx.phase), ctx.time);
        }

        /// <summary>Converte a fase do Input System; fases sem borda caem em Canceled.</summary>
        public static EdgePhase ToPhase(InputActionPhase phase) => phase switch
        {
            InputActionPhase.Started => EdgePhase.Started,
            InputActionPhase.Performed => EdgePhase.Performed,
            _ => EdgePhase.Canceled,
        };

        /// <summary>Desinscreve todos os callbacks.</summary>
        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;
            foreach (InputAction action in _actions)
            {
                if (action == null) continue;
                action.started -= _handler;
                action.performed -= _handler;
                action.canceled -= _handler;
            }
        }
    }
}
