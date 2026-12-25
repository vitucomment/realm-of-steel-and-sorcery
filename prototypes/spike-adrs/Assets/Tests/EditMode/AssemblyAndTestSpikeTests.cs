using System;
using System.Collections;
using System.IO;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using Realm.Core.Attributes;
using Spike;
using Unity.PerformanceTesting;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.TestTools.Constraints;
using Is = UnityEngine.TestTools.Constraints.Is;

/// <summary>Dia 1: testes, assemblies e configuração (ADR-007, ADR-008 1, ADR-003 2/6, ADR-010 6).</summary>
public class AssemblyAndTestSpikeTests
{
    static Assembly Find(string n) => AppDomain.CurrentDomain.GetAssemblies().FirstOrDefault(a => a.GetName().Name == n);

    [Test]
    public void ADR007_1_DevToolsAssemblyPresentInEditor()
    {
        Assert.IsNotNull(Find("Realm.Foundation.DevTools"), "UNITY_EDITOR || DEVELOPMENT_BUILD deveria incluir no Editor");
        var json = File.ReadAllText("Assets/Spike/DevTools/Realm.Foundation.DevTools.asmdef");
        StringAssert.Contains("UNITY_EDITOR || DEVELOPMENT_BUILD", json);
    }

    [TestCase("Realm.Shared")]
    [TestCase("Realm.Foundation.Abstractions")]
    [TestCase("Realm.Core.Attributes")]
    public void ADR007_2_NoEngineModuleCompilesWithoutEngineReferences(string name)
    {
        var a = Find(name); Assert.IsNotNull(a, name + " não compilou/carregou");
        var refs = a.GetReferencedAssemblies().Select(r => r.Name).ToArray();
        Debug.Log($"ADR007_2 {name} refs: {string.Join(",", refs)}");
        Assert.IsFalse(refs.Any(r => r.StartsWith("UnityEngine") || r.StartsWith("UnityEditor")), "referência de engine em módulo noEngineReferences");
    }

    [Test]
    public void ADR007_3_EditModeRunnerFindsThisTest() => Assert.Pass("presença deste caso no XML com testcasecount > 0 é a evidência");

    [TestCase("com.unity.test-framework", "1.9.0")]
    [TestCase("com.unity.test-framework.performance", "6.7.0")]
    [TestCase("com.unity.inputsystem", "6.7.0")]
    public void ADR007_5_PinnedPackagesResolveAsBuiltin(string pkg, string ver)
    {
        var info = UnityEditor.PackageManager.PackageInfo.FindForPackageName(pkg);
        Assert.IsNotNull(info); Debug.Log($"ADR007_5 {pkg} {info.version} source={info.source}");
        Assert.AreEqual(ver, info.version); Assert.AreEqual(UnityEditor.PackageManager.PackageSource.BuiltIn, info.source);
    }

    [Test]
    public void ADR007_6_InputSystemAssemblyName()
    {
        var name = typeof(UnityEngine.InputSystem.InputSystem).Assembly.GetName().Name;
        var all = AppDomain.CurrentDomain.GetAssemblies().Select(a => a.GetName().Name).Where(n => n.Contains("InputSystem") || n.Contains("InputForUI")).OrderBy(n => n);
        Debug.Log($"ADR007_6 assembly do Input System: {name}; relacionados: {string.Join(",", all)}");
        Assert.AreEqual("Unity.InputSystem", name);
    }

    [Test]
    public void ADR008_1_IsNotAllocatingGCMemoryMeasuresZero()
    {
        var sheet = new AttributeSheet(); sheet.SetBase(0, 100); sheet.SetBase(1, 50);
        float sink = 0;
        void Reads() { for (int i = 0; i < 1000; i++) sink += sheet.Read(i & 1); }
        void Swaps() { for (int i = 0; i < 10; i++) sheet.Swap(i, i & 1, i * 0.5f); }
        Reads(); Swaps(); // aquecimento
        Assert.That(() => Reads(), Is.Not.AllocatingGCMemory());
        Assert.That(() => Swaps(), Is.Not.AllocatingGCMemory());
        Debug.Log($"ADR008_1 sink={sink}");
    }

    [Test]
    public void ADR008_1_Control_AllocationIsDetected()
    {
        object keep = null;
        Assert.That(() => { keep = new int[64]; }, Is.AllocatingGCMemory());
        Assert.IsNotNull(keep);
    }

    [Test, Performance]
    public void ADR008_1_PlanB_MeasureMethodGC()
    {
        var sheet = new AttributeSheet(); sheet.SetBase(0, 100);
        Measure.Method(() => { for (int i = 0; i < 1000; i++) sheet.Read(0); }).WarmupCount(2).MeasurementCount(5).GC().Run();
    }

    [Test]
    public void ADR003_6_ActiveInputHandlingIsInputSystem()
    {
        var ps = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset")[0];
        var p = new SerializedObject(ps).FindProperty("activeInputHandler");
        Debug.Log($"ADR003_6 activeInputHandler={p?.intValue}");
        Assert.IsNotNull(p); Assert.AreEqual(1, p.intValue, "1 = Input System Package (New)");
    }

    [Test]
    public void ADR010_6_PhysicsBackendIsPhysX()
    {
        var ms = typeof(Physics).GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static).Where(x => x.Name == "GetCurrentIntegrationInfo").ToArray();
        Debug.Log("ADR010_6 sobrecargas: " + string.Join(" / ", ms.Select(x => x.ReturnType.Name + "(" + string.Join(",", x.GetParameters().Select(q => q.ParameterType.Name)) + ")")));
        var m = ms.FirstOrDefault(x => x.GetParameters().Length == 0 && x.ReturnType.Name == "IntegrationInfo");
        Assert.IsNotNull(m, "Physics.GetCurrentIntegrationInfo não existe");
        object info = Physics.GetCurrentIntegrationInfo();
        var dump = string.Join("; ", info.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance).Select(p => p.Name + "=" + SafeGet(p, info)));
        var list = typeof(Physics).GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static).FirstOrDefault(x => x.Name == "GetIntegrationInfos" && x.GetParameters().Length == 0);
        string all = "n/a"; if (false) all = list == null ? "n/a" : string.Join(" | ", ((IEnumerable)list.Invoke(null, null)).Cast<object>().Select(o => string.Join(",", o.GetType().GetProperties().Select(p => p.Name + "=" + SafeGet(p, o)))));
        var dm = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/DynamicsManager.asset")[0]).FindProperty("m_CurrentBackendId");
        Debug.Log($"ADR010_6 atual: {info.GetType().FullName} {dump}; disponíveis: {all}; m_CurrentBackendId={dm?.longValue}");
        StringAssert.Contains("PhysX", dump);
    }
    static string SafeGet(PropertyInfo p, object o) { try { return Convert.ToString(p.GetValue(o)); } catch (Exception e) { return "!" + e.GetType().Name; } }

    [Test]
    public void ADR010_1_SettingsAndMatrixPersistedInDynamicsManager()
    {
        var text = File.ReadAllText("ProjectSettings/DynamicsManager.asset");
        string Field(string n) => text.Split('\n').First(l => l.TrimStart().StartsWith(n + ":")).Split(':')[1].Trim();
        Debug.Log($"ADR010_1 DynamicsManager em disco: m_SimulationMode={Field("m_SimulationMode")} m_AutoSyncTransforms={Field("m_AutoSyncTransforms")} m_QueriesHitTriggers={Field("m_QueriesHitTriggers")} m_QueriesHitBackfaces={Field("m_QueriesHitBackfaces")} matriz={Field("m_LayerCollisionMatrix").Substring(0, 24)}...");
        Assert.AreEqual("2", Field("m_SimulationMode")); Assert.AreEqual("0", Field("m_AutoSyncTransforms")); Assert.AreEqual("0", Field("m_QueriesHitTriggers")); Assert.AreEqual("0", Field("m_QueriesHitBackfaces"));
        for (int a = 0; a < 32; a++) for (int b = 0; b < 32; b++)
        {
            bool shouldCollide = (a == 8 && (b == 6 || b == 7)) || (b == 8 && (a == 6 || a == 7));
            Assert.AreEqual(!shouldCollide, Physics.GetIgnoreLayerCollision(a, b), $"par {a}-{b}");
        }
    }
}

/// <summary>ADR-003 item 2 e ADR-008 item 3: duas entradas no Play Mode sem domain reload.</summary>
public class PlayModeReentrySpikeTests
{
    [UnityTest]
    public IEnumerator ADR003_2_TwoPlayModeEntriesWithoutDomainReloadDoNotLeak()
    {
        Debug.Log($"ADR003_2 EnterPlayModeOptionsEnabled={EditorSettings.enterPlayModeOptionsEnabled} options={EditorSettings.enterPlayModeOptions}");
        Assert.IsTrue(EditorSettings.enterPlayModeOptionsEnabled); Assert.IsTrue((EditorSettings.enterPlayModeOptions & EnterPlayModeOptions.DisableDomainReload) != 0);
        int entries0 = LeakProbe.EntryCount, unreset0 = LeakProbe.UnresetCounter;
        yield return new EnterPlayMode();
        int s1 = LeakProbe.SessionRegistrations, subs1 = LeakProbe.SubscriberCount;
        yield return new ExitPlayMode();
        yield return new EnterPlayMode();
        int s2 = LeakProbe.SessionRegistrations, subs2 = LeakProbe.SubscriberCount;
        int entries = LeakProbe.EntryCount - entries0, unreset = LeakProbe.UnresetCounter - unreset0;
        yield return new ExitPlayMode();
        Debug.Log($"ADR003_2 entradas contadas={entries} controleSemZerar={unreset} sessao1={s1}/{subs1} sessao2={s2}/{subs2}");
        Assert.AreEqual(2, entries, "estático sobreviveu: domínio não recarregou (pré-condição)");
        Assert.AreEqual(2, unreset, "controle: estado sem zerar vaza entre sessões");
        Assert.AreEqual(1, s2, "estado zerado na SubsystemRegistration não vaza"); Assert.AreEqual(1, subs2, "assinantes não duplicam");
    }
}
