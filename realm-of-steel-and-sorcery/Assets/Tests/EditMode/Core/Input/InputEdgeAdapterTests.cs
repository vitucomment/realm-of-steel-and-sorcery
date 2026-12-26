using System;
using NUnit.Framework;
using Realm.Core.Input;
using UnityEngine.InputSystem;

namespace Realm.Tests.EditMode.Core.Input
{
    /// <summary>input-003: o adaptador grava started/performed/canceled com ctx.time e desinscreve no Dispose.</summary>
    public class InputEdgeAdapterTests : InputTestFixture
    {
        [Test]
        public void ButtonPressAndRelease_RecordsEdgesWithEventTime()
        {
            var keyboard = InputSystem.AddDevice<Keyboard>();
            var map = new InputActionMap("gameplay");
            map.AddAction("Mover", InputActionType.Value, "<Keyboard>/w");
            map.AddAction("Fraco", InputActionType.Button, "<Keyboard>/space");
            var buffer = new InputEdgeBuffer(16);
            using var adapter = new InputSystemEdgeAdapter(map, buffer);
            map.Enable();

            Press(keyboard.spaceKey, 1.25);
            Release(keyboard.spaceKey, 1.5);
            Span<InputEdge> output = stackalloc InputEdge[8];
            int n = buffer.Consume(10.0, output);

            Assert.GreaterOrEqual(n, 2);
            Assert.AreEqual(1, output[0].ActionIndex);
            Assert.AreEqual(EdgePhase.Started, output[0].Phase);
            Assert.AreEqual(1.25, output[0].Time, 1e-6);
            Assert.AreEqual(EdgePhase.Canceled, output[n - 1].Phase);
            Assert.AreEqual(1.5, output[n - 1].Time, 1e-6);
            map.Disable();
        }

        [Test]
        public void Dispose_StopsRecording()
        {
            var keyboard = InputSystem.AddDevice<Keyboard>();
            var map = new InputActionMap("gameplay");
            map.AddAction("Fraco", InputActionType.Button, "<Keyboard>/space");
            var buffer = new InputEdgeBuffer(16);
            var adapter = new InputSystemEdgeAdapter(map, buffer);
            map.Enable();

            adapter.Dispose();
            Press(keyboard.spaceKey, 2.0);

            Assert.AreEqual(0, buffer.Count);
            map.Disable();
        }
    }
}
