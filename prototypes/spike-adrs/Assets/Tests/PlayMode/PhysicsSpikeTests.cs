using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using Realm.Shared;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

/// <summary>Dia 1: passo fixo e física (ADR-003 1, ADR-005 1, ADR-010 1/2/4/5).</summary>
public class PhysicsSpikeTests
{
    readonly List<GameObject> _made = new List<GameObject>();
    SimulationMode _modeAtStart; bool _autoSyncAtStart, _trigAtStart, _backAtStart;

    [SetUp]
    public void SetUp()
    {
        _modeAtStart = Physics.simulationMode; _autoSyncAtStart = Physics.autoSyncTransforms; _trigAtStart = Physics.queriesHitTriggers; _backAtStart = Physics.queriesHitBackfaces;
        Physics.simulationMode = SimulationMode.Script; Physics.autoSyncTransforms = false; Physics.queriesHitTriggers = false; Physics.queriesHitBackfaces = false;
        Physics.IgnoreLayerCollision(PhysicsLayers.ActorBody, PhysicsLayers.ActorBody, true);
        Physics.IgnoreLayerCollision(PhysicsLayers.Environment, PhysicsLayers.ActorBody, false);
    }
    [TearDown]
    public void TearDown()
    {
        foreach (var g in _made) if (g != null) Object.DestroyImmediate(g);
        _made.Clear(); Physics.SyncTransforms();
        Physics.queriesHitTriggers = false; Physics.queriesHitBackfaces = false;
        Physics.IgnoreLayerCollision(PhysicsLayers.ActorBody, PhysicsLayers.ActorBody, true);
    }

    GameObject Box(Vector3 p, Vector3 s, int layer = PhysicsLayers.Environment) { var g = GameObject.CreatePrimitive(PrimitiveType.Cube); g.layer = layer; g.transform.position = p; g.transform.localScale = s; _made.Add(g); return g; }
    CharacterController Cc(Vector3 p, float minMove = 0f)
    {
        var g = new GameObject("cc") { layer = PhysicsLayers.ActorBody }; g.transform.position = p; _made.Add(g);
        var c = g.AddComponent<CharacterController>(); c.radius = 0.5f; c.height = 2f; c.center = new Vector3(0, 1, 0); c.skinWidth = 0.05f; c.minMoveDistance = minMove; c.stepOffset = 0.3f; c.enableOverlapRecovery = true; return c;
    }

    [Test]
    public void ADR010_0_SavedSettingsWereActiveBeforeSetUp()
    {
        Assert.AreEqual(SimulationMode.Script, _modeAtStart, "simulationMode gravado no DynamicsManager");
        Assert.IsFalse(_autoSyncAtStart, "autoSyncTransforms"); Assert.IsFalse(_trigAtStart, "queriesHitTriggers"); Assert.IsFalse(_backAtStart, "queriesHitBackfaces");
        Assert.IsTrue(Physics.GetIgnoreLayerCollision(8, 8)); Assert.IsFalse(Physics.GetIgnoreLayerCollision(6, 8)); Assert.IsFalse(Physics.GetIgnoreLayerCollision(7, 8)); Assert.IsTrue(Physics.GetIgnoreLayerCollision(0, 0));
    }

    [Test]
    public void ADR010_1_MoveCollidesWithEnvironmentLayer()
    {
        Box(new Vector3(3, 2, 0), new Vector3(1, 4, 4)); var c = Cc(Vector3.zero); Physics.SyncTransforms();
        var flags = c.Move(new Vector3(5, 0, 0));
        Debug.Log($"ADR010_1 wall: x={c.transform.position.x:F4} flags={flags}");
        Assert.That(c.transform.position.x, Is.LessThan(2.05f)); Assert.That(c.transform.position.x, Is.GreaterThan(1.8f));
        Assert.IsTrue((flags & CollisionFlags.Sides) != 0);
    }

    [Test]
    public void ADR010_1_ActorBodyControllersPassThroughEachOther()
    {
        var a = Cc(Vector3.zero); var b = Cc(new Vector3(2, 0, 0)); Physics.SyncTransforms();
        var flags = a.Move(new Vector3(4, 0, 0));
        Debug.Log($"ADR010_1 cc-cc ignorado: a.x={a.transform.position.x:F4} b.x={b.transform.position.x:F4} flags={flags}");
        Assert.That(a.transform.position.x, Is.EqualTo(4f).Within(0.01f)); Assert.That(b.transform.position.x, Is.EqualTo(2f).Within(0.001f));
    }

    [Test]
    public void ADR010_1_Control_ActorBodyControllersBlockWhenMatrixPairEnabled()
    {
        Physics.IgnoreLayerCollision(8, 8, false);
        var a = Cc(Vector3.zero); var b = Cc(new Vector3(2, 0, 0)); Physics.SyncTransforms();
        var flags = a.Move(new Vector3(4, 0, 0));
        Debug.Log($"ADR010_1 controle cc-cc ligado: a.x={a.transform.position.x:F4} flags={flags}");
        Assert.That(a.transform.position.x, Is.LessThan(1.5f), "com o par 8-8 ligado, o CC deveria bloquear (prova que o teste anterior depende da matriz)");
    }

    [Test]
    public void ADR010_2_MinMoveDistanceZeroAppliesTenthOfMillimeter()
    {
        var c = Cc(Vector3.zero, 0f); Physics.SyncTransforms();
        float x0 = c.transform.position.x; c.Move(new Vector3(0.0001f, 0, 0)); float one = c.transform.position.x - x0;
        for (int i = 0; i < 99; i++) c.Move(new Vector3(0.0001f, 0, 0));
        float hundred = c.transform.position.x - x0;
        Debug.Log($"ADR010_2 min=0: 1x0.1mm -> {one * 1000f:F5} mm; 100x0.1mm -> {hundred * 1000f:F4} mm");
        Assert.That(one, Is.EqualTo(0.0001f).Within(0.00001f)); Assert.That(hundred, Is.EqualTo(0.01f).Within(0.0001f));
    }

    [Test]
    public void ADR010_2_Control_DefaultMinMoveDistanceDropsTenthOfMillimeter()
    {
        var c = Cc(Vector3.zero, 0.001f); Physics.SyncTransforms();
        float x0 = c.transform.position.x; for (int i = 0; i < 100; i++) c.Move(new Vector3(0.0001f, 0, 0));
        float moved = c.transform.position.x - x0;
        Debug.Log($"ADR010_2 controle min=0.001: 100x0.1mm -> {moved * 1000f:F4} mm");
        Assert.That(moved, Is.LessThan(0.001f), "com minMoveDistance=0.001 o deslocamento lento deveria ser descartado");
    }

    [Test]
    public void ADR010_4_QueriesIgnoreTriggers()
    {
        var t = Box(new Vector3(0, 0, 5), Vector3.one); t.GetComponent<Collider>().isTrigger = true; Physics.SyncTransforms();
        int mask = 1 << PhysicsLayers.Environment;
        bool ray = Physics.Raycast(Vector3.zero, Vector3.forward, out _, 10, mask);
        bool sphere = Physics.SphereCast(Vector3.zero, 0.2f, Vector3.forward, out _, 10, mask);
        Physics.queriesHitTriggers = true;
        bool rayOn = Physics.Raycast(Vector3.zero, Vector3.forward, out _, 10, mask);
        bool sphereOn = Physics.SphereCast(Vector3.zero, 0.2f, Vector3.forward, out _, 10, mask);
        Debug.Log($"ADR010_4 triggers: off ray={ray} sphere={sphere}; on ray={rayOn} sphere={sphereOn}");
        Assert.IsFalse(ray); Assert.IsFalse(sphere); Assert.IsTrue(rayOn, "controle"); Assert.IsTrue(sphereOn, "controle");
    }

    GameObject BackfacingQuad()
    {
        var q = GameObject.CreatePrimitive(PrimitiveType.Quad); q.layer = PhysicsLayers.Environment; q.transform.position = new Vector3(0, 0, 5); q.transform.localScale = new Vector3(4, 4, 1);
        q.transform.rotation = Quaternion.Euler(0, 180, 0); _made.Add(q); Physics.SyncTransforms(); return q;
    }

    [Test]
    public void ADR010_4_RaycastIgnoresBackfaces()
    {
        BackfacingQuad(); int mask = 1 << PhysicsLayers.Environment;
        bool off = Physics.Raycast(Vector3.zero, Vector3.forward, out _, 10, mask);
        bool frontOff = Physics.Raycast(new Vector3(0, 0, 10), Vector3.back, out _, 10, mask);
        Physics.queriesHitBackfaces = true; bool on = Physics.Raycast(Vector3.zero, Vector3.forward, out _, 10, mask);
        Debug.Log($"ADR010_4 backface ray: off={off} frontFaceOff={frontOff} on={on}");
        Assert.IsTrue(frontOff, "controle: face frontal tem de ser atingida"); Assert.IsFalse(off); Assert.IsTrue(on, "controle");
    }

    [Test]
    public void ADR010_4_SphereCastIgnoresBackfaces()
    {
        BackfacingQuad(); int mask = 1 << PhysicsLayers.Environment;
        bool off = Physics.SphereCast(Vector3.zero, 0.2f, Vector3.forward, out _, 10, mask);
        Physics.queriesHitBackfaces = true; bool on = Physics.SphereCast(Vector3.zero, 0.2f, Vector3.forward, out _, 10, mask);
        Debug.Log($"ADR010_4 backface sphere: off={off} on={on}");
        Assert.IsFalse(off, "SphereCast atingiu a face traseira com queriesHitBackfaces=false");
    }

    [Test]
    public void ADR010_5_TeleportThenMoveStartsFromNewPosition()
    {
        var c = Cc(Vector3.zero); Physics.SyncTransforms(); c.Move(new Vector3(0.1f, 0, 0));
        c.enabled = false; c.transform.SetPositionAndRotation(new Vector3(10, 0, 0), Quaternion.Euler(0, 90, 0)); c.enabled = true;
        bool seenAtTeleport = Physics.Raycast(new Vector3(10f, 1, -5), Vector3.forward, out _, 10, 1 << 8);
        bool seenAtOrigin = Physics.Raycast(new Vector3(0.1f, 1, -5), Vector3.forward, out _, 10, 1 << 8);
        c.Move(new Vector3(0.1f, 0, 0));
        Debug.Log($"ADR010_5 teleport+move: x={c.transform.position.x:F4}; consulta sem sync global logo apos Teleport: ve em x=10 {seenAtTeleport}, ve na origem {seenAtOrigin}");
        Assert.That(c.transform.position.x, Is.EqualTo(10.1f).Within(0.001f));
    }

    [Test]
    public void ADR010_5_Control_DirectTransformWriteIsUndoneByMove()
    {
        var c = Cc(Vector3.zero); Physics.SyncTransforms(); c.Move(new Vector3(0.1f, 0, 0));
        c.transform.position = new Vector3(20, 0, 0); c.Move(new Vector3(0.1f, 0, 0));
        Debug.Log($"ADR010_5 controle escrita direta: x={c.transform.position.x:F4}");
        Assert.That(c.transform.position.x, Is.LessThan(1f), "risco do ADR-010: escrita direta é desfeita pelo Move seguinte");
    }

    [Test]
    public void ADR003_1_SyncTransformsMakesMoveAndEnvironmentSweepsCoherent()
    {
        var wall = Box(new Vector3(3, 2, 0), new Vector3(1, 4, 4)); var c = Cc(new Vector3(0, 0, 0)); Physics.SyncTransforms();
        wall.transform.position = new Vector3(6, 2, 0);
        Physics.Raycast(new Vector3(0, 1, 0), Vector3.right, out var before, 20, 1 << 6);
        Physics.SyncTransforms();
        Physics.Raycast(new Vector3(0, 1, 0), Vector3.right, out var after, 20, 1 << 6);
        c.Move(new Vector3(10, 0, 0));
        bool ccSeen = Physics.Raycast(new Vector3(c.transform.position.x, 1, -5), Vector3.forward, out _, 10, 1 << 8);
        bool ccSeenOld = Physics.Raycast(new Vector3(0, 1, -5), Vector3.forward, out _, 10, 1 << 8);
        Physics.SyncTransforms(); // etapa 3b
        bool ccSeenAfter3b = Physics.Raycast(new Vector3(c.transform.position.x, 1, -5), Vector3.forward, out _, 10, 1 << 8);
        bool ccSeenOldAfter3b = Physics.Raycast(new Vector3(0, 1, -5), Vector3.forward, out _, 10, 1 << 8);
        Debug.Log($"ADR003_1 ray antes da sync x={before.point.x:F3}, depois x={after.point.x:F3}, cc.x apos Move={c.transform.position.x:F3}; consulta ve CC na posicao nova sem sync={ccSeen}, na antiga={ccSeenOld}; apos 3b nova={ccSeenAfter3b}, antiga={ccSeenOldAfter3b}");
        ccSeen = ccSeenAfter3b && !ccSeenOldAfter3b;
        Assert.That(before.point.x, Is.EqualTo(2.5f).Within(0.01f), "sem sync a consulta vê a cena antiga (autoSync desligado)");
        Assert.That(after.point.x, Is.EqualTo(5.5f).Within(0.01f));
        Assert.That(c.transform.position.x, Is.InRange(4.8f, 5.05f));
        // consulta contra a cápsula do CC: ver ADR003_1_QueriesSeeControllerRootAfterSync
    }


    bool SeeCc(float x) => Physics.Raycast(new Vector3(x, 1, -5), Vector3.forward, out _, 10, 1 << 8);
    bool SeeCcAll(float x) => Physics.Raycast(new Vector3(x, 1, -5), Vector3.forward, out _, 10, ~0);

    [Test]
    public void ADR003_1_Diag_ControllerQueryPoseAfterMove()
    {
        var c = Cc(Vector3.zero); Physics.SyncTransforms();
        var log = new System.Text.StringBuilder();
        log.Append($"criado+sync: ve0={SeeCc(0)} ve0(todas camadas)={SeeCcAll(0)} layer={c.gameObject.layer}; ");
        c.Move(new Vector3(5, 0, 0));
        log.Append($"apos Move x={c.transform.position.x:F2}: ve0={SeeCc(0)} ve5={SeeCc(5)}; ");
        Physics.SyncTransforms();
        log.Append($"apos SyncTransforms: ve0={SeeCc(0)} ve5={SeeCc(5)}; ");
        c.transform.position = c.transform.position; Physics.SyncTransforms();
        log.Append($"apos tocar transform+Sync: ve0={SeeCc(0)} ve5={SeeCc(5)}; ");
        c.enabled = false; c.enabled = true;
        log.Append($"apos desligar/religar CC: ve0={SeeCc(0)} ve5={SeeCc(5)}; ");
        c.Move(new Vector3(3, 0, 0));
        log.Append($"apos 2o Move x={c.transform.position.x:F2}: ve5={SeeCc(5)} ve8={SeeCc(8)}; ");
        Physics.Simulate(0.0001f);
        log.Append($"apos Physics.Simulate(1e-4) (diagnostico): ve5={SeeCc(5)} ve8={SeeCc(8)} x={c.transform.position.x:F2}");
        Debug.Log("ADR003_1_Diag " + log);
        Assert.Pass(log.ToString());
    }

    [Test]
    public void ADR003_1_QueriesSeeControllerRootAfterSync()
    {
        var c = Cc(Vector3.zero); c.enabled = false; c.enabled = true; Physics.SyncTransforms();
        bool before = SeeCc(0);
        c.Move(new Vector3(5, 0, 0)); Physics.SyncTransforms(); // etapa 3 + 3b
        bool atNew = SeeCc(5), atOld = SeeCc(0);
        Debug.Log($"ADR003_1 consulta contra ActorBody: antes ve0={before}; apos Move+SyncTransforms ve5={atNew} ve0(antiga)={atOld}");
        Assert.IsTrue(before, "pré-condição"); Assert.IsTrue(atNew && !atOld, "a cápsula do CC nas consultas não acompanhou Move + SyncTransforms");
    }

    [UnityTest]
    public IEnumerator ADR003_1_ScriptModeDoesNotSimulateAutomatically()
    {
        var g = Box(new Vector3(50, 10, 0), Vector3.one); var rb = g.AddComponent<Rigidbody>(); Physics.SyncTransforms();
        for (int i = 0; i < 15; i++) yield return new WaitForFixedUpdate();
        Debug.Log($"ADR003_1 rigidbody y apos 15 FixedUpdates em Script={g.transform.position.y:F4}");
        Assert.That(g.transform.position.y, Is.EqualTo(10f).Within(1e-4f));
    }

    [Test]
    public void ADR005_1_SphereCastUsesSceneSyncedAtStep3b()
    {
        var wall = Box(new Vector3(3, 2, 0), new Vector3(1, 4, 4)); Physics.SyncTransforms();
        wall.transform.position = new Vector3(6, 2, 0);
        Physics.SphereCast(new Vector3(0, 1, 0), 0.25f, Vector3.right, out var before, 20, 1 << 6);
        Physics.SyncTransforms();
        Physics.SphereCast(new Vector3(0, 1, 0), 0.25f, Vector3.right, out var after, 20, 1 << 6);
        Debug.Log($"ADR005_1 spherecast dist antes={before.distance:F3} depois={after.distance:F3}");
        Assert.That(before.distance, Is.EqualTo(2.25f).Within(0.02f)); Assert.That(after.distance, Is.EqualTo(5.25f).Within(0.02f));
    }

    [UnityTest]
    public IEnumerator ADR003_3_AdditiveLoadAndUnloadKeepPersistentScene()
    {
        var persistent = new GameObject("PersistentRoot"); _made.Add(persistent); var active = SceneManager.GetActiveScene();
        yield return SceneManager.LoadSceneAsync("Arena", LoadSceneMode.Additive);
        var arena = SceneManager.GetSceneByName("Arena");
        Assert.IsTrue(arena.isLoaded); Assert.IsTrue(GameObject.Find("ArenaMarker") != null); Assert.IsTrue(persistent != null);
        yield return SceneManager.UnloadSceneAsync(arena);
        Debug.Log($"ADR003_3 apos descarga: persistente={persistent != null} ativa={SceneManager.GetActiveScene().name} arenaMarker={GameObject.Find("ArenaMarker") != null}");
        Assert.IsTrue(persistent != null); Assert.AreEqual(active, SceneManager.GetActiveScene()); Assert.IsTrue(GameObject.Find("ArenaMarker") == null);
    }

    [UnityTest]
    public IEnumerator ADR003_5_InputTimeBaseObservation()
    {
        yield return null;
        double input = UnityEngine.InputSystem.LowLevel.InputState.currentTime, rt = Time.realtimeSinceStartupAsDouble;
        Debug.Log($"ADR003_5 base de tempo: InputState.currentTime={input:F4} realtimeSinceStartupAsDouble={rt:F4} Time.unscaledTimeAsDouble={Time.unscaledTimeAsDouble:F4}");
        Assert.That(System.Math.Abs(input - rt), Is.LessThan(0.5));
    }

    [Test]
    public void ADR006_7_NumRealVoicesAcceptsVoicesMaxPlus4()
    {
        var cfg = AudioSettings.GetConfiguration(); int before = cfg.numRealVoices; int target = 32 + 4; // vozes_max hipotético = 32
        cfg.numRealVoices = target; bool ok = AudioSettings.Reset(cfg); var after = AudioSettings.GetConfiguration();
        Debug.Log($"ADR006_7 numRealVoices antes={before} pedido={target} Reset={ok} depois={after.numRealVoices} dspBuffer={after.dspBufferSize} sampleRate={after.sampleRate} speakerMode={after.speakerMode}");
        Assert.IsTrue(ok); Assert.AreEqual(target, after.numRealVoices);
    }
    [Test]
    public void ADR010_C10_RotateRootEachStepBeforeMove()
    {
        // ADR-010 emenda C10: girar a raiz por transform.rotation com o CC ligado, a cada passo, antes do Move
        var c = Cc(Vector3.zero); Physics.SyncTransforms();
        const float dt = 1f / 60f, speed = 3f, yawPerStep = 3f; float maxJump = 0f, maxDirErr = 0f, maxStepErr = 0f; float yaw = 0f;
        for (int s = 0; s < 120; s++)
        {
            Vector3 before = c.transform.position;
            yaw += yawPerStep; c.transform.rotation = Quaternion.Euler(0, yaw, 0);
            maxJump = Mathf.Max(maxJump, (c.transform.position - before).magnitude);
            Vector3 fwd = c.transform.forward; c.Move(fwd * speed * dt);
            Vector3 d = c.transform.position - before;
            maxStepErr = Mathf.Max(maxStepErr, Mathf.Abs(d.magnitude - speed * dt));
            maxDirErr = Mathf.Max(maxDirErr, Vector3.Angle(d, fwd));
            Physics.SyncTransforms();
        }
        float rotErr = Quaternion.Angle(c.transform.rotation, Quaternion.Euler(0, yaw, 0));
        // colisão: encara uma parede a +X girando a raiz no próprio passo e anda até ela
        var start = c.transform.position; Box(start + new Vector3(3, 2, 0), new Vector3(1, 4, 4)); Physics.SyncTransforms();
        CollisionFlags flags = CollisionFlags.None;
        for (int s = 0; s < 90; s++) { c.transform.rotation = Quaternion.Euler(0, 90f + Mathf.Sin(s * 0.3f) * 2f, 0); flags = c.Move(c.transform.forward * speed * dt); Physics.SyncTransforms(); }
        float reached = c.transform.position.x - start.x;
        Debug.Log($"ADR010_C10 120 passos girando {yawPerStep} graus/passo: saltoMax={maxJump * 1000f:F4} mm erroPassoMax={maxStepErr * 1000f:F4} mm desvioDirMax={maxDirErr:F4} graus rotacaoFinalErr={rotErr:F4} graus; parede: avancou={reached:F4} m (esperado ~1,95) flags={flags}");
        Assert.That(maxJump, Is.LessThan(1e-5f), "girar a raiz não pode mover a posição");
        Assert.That(maxDirErr, Is.LessThan(0.5f), "o Move do mesmo passo deve usar a frente nova");
        Assert.That(maxStepErr, Is.LessThan(1e-4f));
        Assert.That(rotErr, Is.LessThan(0.01f), "o Move não pode desfazer a rotação");
        Assert.That(reached, Is.InRange(1.85f, 2.05f), "colisão com a parede da camada 6");
    }
}
