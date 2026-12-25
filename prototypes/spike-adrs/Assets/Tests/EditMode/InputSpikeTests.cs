using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>Dia 2 Entrada: ADR-003 itens 4 e 5.</summary>
public class InputSpikeTests : InputTestFixture
{
    [Test]
    public void ADR003_4_MapSwitchKeepsPauseAndDisableCancelsWithoutRequest()
    {
        var kb = InputSystem.AddDevice<Keyboard>();
        var asset = ScriptableObject.CreateInstance<InputActionAsset>();
        var gameplay = asset.AddActionMap("gameplay"); var attack = gameplay.AddAction("Attack", InputActionType.Button, "<Keyboard>/j");
        var ui = asset.AddActionMap("ui"); var pause = ui.AddAction("Pause", InputActionType.Button, "<Keyboard>/escape");
        var sistema = asset.AddActionMap("sistema"); sistema.AddAction("Noop", InputActionType.Button, "<Keyboard>/f12");
        int requests = 0, canceled = 0, pauses = 0;
        attack.performed += _ => requests++; attack.canceled += _ => canceled++; pause.performed += _ => pauses++;

        // estado Combate: gameplay + ui
        gameplay.Enable(); ui.Enable(); sistema.Enable();
        Press(kb.escapeKey); Release(kb.escapeKey);
        Press(kb.jKey); // segura o ataque
        Assert.AreEqual(1, requests); Assert.AreEqual(1, pauses);
        // troca para Pausado: desativa gameplay com J segurado
        gameplay.Disable();
        Debug.Log($"ADR003_4 apos Disable com J segurado: canceled={canceled} requests={requests} phase={attack.phase}");
        Assert.AreEqual(1, canceled, "Disable deveria disparar canceled"); Assert.AreEqual(1, requests, "canceled não pode gerar pedido");
        Release(kb.jKey);
        Press(kb.escapeKey); Release(kb.escapeKey);
        Assert.AreEqual(2, pauses, "pausa continua funcionando no estado Pausado");
        Press(kb.jKey); Release(kb.jKey);
        Assert.AreEqual(1, requests, "gameplay desligado não gera pedido");
        gameplay.Enable(); Press(kb.jKey); Release(kb.jKey);
        Debug.Log($"ADR003_4 final: requests={requests} pauses={pauses} canceled={canceled}");
        Assert.AreEqual(2, requests);
        Object.DestroyImmediate(asset);
    }

    [TestCase(30)]
    [TestCase(60)]
    [TestCase(144)]
    public void ADR003_5_CtxTimeAssignsPressToCorrectStep(int fps)
    {
        var kb = InputSystem.AddDevice<Keyboard>();
        var map = new InputActionMap("gameplay"); var attack = map.AddAction("Attack", InputActionType.Button, "<Keyboard>/j");
        var edges = new List<double>(); attack.performed += ctx => edges.Add(ctx.time);
        map.Enable();
        const double h = 1.0 / 60.0; double frame = 1.0 / fps; double t0 = 10.0; currentTime = t0; InputSystem.Update();
        // apertos em instantes conhecidos, deliberadamente perto das bordas dos passos
        var pressTimes = new List<double>(); for (int k = 0; k < 24; k++) pressTimes.Add(t0 + 0.002 + k * 0.0371 + ((k % 3 == 0) ? h * 0.98 : 0));
        double acc = 0; long stepIndex = 0; int next = 0; var consumedAt = new Dictionary<double, long>(); var mismatches = 0; double maxTimeErr = 0;
        int cursor = 0; double now = t0;
        while (now < t0 + 1.0)
        {
            double start = now, end = now + frame;
            while (next < pressTimes.Count && pressTimes[next] <= end) { Press(kb.jKey, pressTimes[next], queueEventOnly: true); Release(kb.jKey, pressTimes[next] + 0.0005 <= end ? pressTimes[next] + 0.0005 : end, queueEventOnly: true); next++; }
            currentTime = end; InputSystem.Update(); now = end;
            // laço do ADR-003: fim real de cada passo interpolado no quadro
            double accStart = acc; acc += frame; int steps = 0;
            while (acc >= h - 1e-12 && steps < 8)
            {
                double consumed = (h * (steps + 1)) - accStart; double stepEndReal = start + (end - start) * (consumed / frame);
                while (cursor < edges.Count && edges[cursor] <= stepEndReal + 1e-9) { consumedAt[edges[cursor]] = stepIndex; cursor++; }
                acc -= h; steps++; stepIndex++;
            }
        }
        Assert.AreEqual(pressTimes.Count, edges.Count, "todas as bordas chegaram");
        for (int i = 0; i < pressTimes.Count; i++)
        {
            maxTimeErr = System.Math.Max(maxTimeErr, System.Math.Abs(edges[i] - pressTimes[i]));
            long expected = (long)System.Math.Ceiling((pressTimes[i] - t0) / h - 1e-9) - 1;
            if (!consumedAt.TryGetValue(edges[i], out var got) || got != expected) mismatches++;
        }
        Debug.Log($"ADR003_5 fps={fps} bordas={edges.Count} erroMax(ctx.time-evento)={maxTimeErr:E2}s passosErrados={mismatches}");
        Assert.That(maxTimeErr, Is.LessThan(1e-6), "ctx.time deve ser o instante do evento, não o do quadro");
        Assert.AreEqual(0, mismatches);
    }
}
