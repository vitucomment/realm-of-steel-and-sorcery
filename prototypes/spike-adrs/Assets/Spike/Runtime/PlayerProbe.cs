// PROTOTYPE - NOT FOR PRODUCTION
using System;
using System.Diagnostics;
using System.Linq;
using System.Text;
using Realm.Foundation.Abstractions;
using UnityEngine;
namespace Spike
{
    /// <summary>Roda no player: descobre e instancia instaladores (ADR-007 1/4) e mede a locomoção com 20 CCs (ADR-010 3, proxy).</summary>
    public sealed class PlayerProbe : MonoBehaviour
    {
        [SerializeField] GameObject _animModel; [SerializeField] AnimationClip _twoHand, _step, _combo, _comboAdditive;
#if ENABLE_IL2CPP
        const string Backend = "IL2CPP";
#else
        const string Backend = "Mono";
#endif
        void Start()
        {
            var sb = new StringBuilder();
            sb.AppendLine("platform=" + Application.platform + " dev=" + UnityEngine.Debug.isDebugBuild + " backend=" + Backend + " unity=" + Application.unityVersion);
            var asms = AppDomain.CurrentDomain.GetAssemblies().Where(a => a.GetName().Name.StartsWith("Realm.")).OrderBy(a => a.GetName().Name).ToArray();
            sb.AppendLine("realmAssemblies=" + string.Join(",", asms.Select(a => a.GetName().Name)));
            foreach (var a in asms)
            {
                Type[] types; try { types = a.GetTypes(); } catch (Exception e) { sb.AppendLine("GetTypesFail " + a.GetName().Name + " " + e.GetType().Name); continue; }
                foreach (var t in types.Where(t => !t.IsAbstract && typeof(IServiceInstaller).IsAssignableFrom(t)))
                {
                    try { ((IServiceInstaller)Activator.CreateInstance(t)).Install(); sb.AppendLine("ServiceInstallerOK " + t.FullName); }
                    catch (Exception e) { sb.AppendLine("ServiceInstallerFAIL " + t.FullName + " " + e.GetType().Name); }
                }
                if (a.GetName().Name.EndsWith(".DevTools"))
                    foreach (DevInstallerAttribute d in a.GetCustomAttributes(typeof(DevInstallerAttribute), false))
                    {
                        try { ((IDevInstaller)Activator.CreateInstance(d.InstallerType)).Install(); sb.AppendLine("DevInstallerOK " + d.InstallerType.FullName + " order=" + d.Order); }
                        catch (Exception e) { sb.AppendLine("DevInstallerFAIL " + d.InstallerType.FullName + " " + e.GetType().Name); }
                    }
            }
            sb.Append(LocomotionBench.Run(20, 600));
            if (_animModel != null) { sb.Append(AnimationBench.Run(_animModel, _twoHand, _step, _combo, _comboAdditive, 6, 600)); sb.Append(AnimationBench.Run(_animModel, _twoHand, _step, _combo, _comboAdditive, 20, 600)); }
            sb.Append(CostBenches.Attributes(20, 10, 600));
            sb.Append(CostBenches.Camera(10, 600));
            sb.Append(CostBenches.Audio());
            var path = Environment.GetCommandLineArgs().SkipWhile(x => x != "-spikeOut").Skip(1).FirstOrDefault() ?? (Application.persistentDataPath + "/spike-probe.txt");
            System.IO.File.WriteAllText(path, sb.ToString());
            UnityEngine.Debug.Log("SPIKE_PROBE\n" + sb);
            Application.Quit(0);
        }
    }

    /// <summary>Proxy da etapa 3 do ADR-010: 20 Move + 190 pares XZ + 20 Move curtos + SyncTransforms, por passo.</summary>
    public static class LocomotionBench
    {
        public static string Run(int actors, int steps)
        {
            Physics.simulationMode = SimulationMode.Script; Physics.autoSyncTransforms = false;
            Physics.IgnoreLayerCollision(8, 8, true);
            var floor = GameObject.CreatePrimitive(PrimitiveType.Cube); floor.layer = 6; floor.transform.localScale = new Vector3(100, 1, 100); floor.transform.position = new Vector3(0, -0.5f, 0);
            for (int w = 0; w < 4; w++) { var wall = GameObject.CreatePrimitive(PrimitiveType.Cube); wall.layer = 6; wall.transform.position = new Vector3(w * 3 - 4.5f, 1, 3); wall.transform.localScale = new Vector3(1, 2, 1); }
            var cc = new CharacterController[actors]; var pos = new Vector3[actors];
            for (int i = 0; i < actors; i++)
            {
                var go = new GameObject("a" + i) { layer = 8 }; go.transform.position = new Vector3((i % 5) * 1.5f - 3, 0.05f, (i / 5) * 1.5f - 3);
                var c = go.AddComponent<CharacterController>(); c.radius = 0.4f; c.height = 1.8f; c.center = new Vector3(0, 0.9f, 0); c.skinWidth = 0.04f; c.minMoveDistance = 0; c.enableOverlapRecovery = true; cc[i] = c;
            }
            Physics.SyncTransforms();
            const float dt = 1f / 60f; var times = new double[steps]; var sw = new Stopwatch(); float t = 0;
            for (int s = 0; s < steps; s++)
            {
                t += dt; sw.Restart();
                for (int i = 0; i < actors; i++) pos[i] = cc[i].transform.position;
                for (int i = 0; i < actors; i++) { float a = t + i; var d = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)) * (3f * dt) + Vector3.down * (9.81f * dt * dt); cc[i].Move(d); }
                for (int i = 0; i < actors; i++)
                {
                    Vector3 push = Vector3.zero;
                    for (int j = 0; j < actors; j++) { if (i == j) continue; float dx = pos[i].x - pos[j].x, dz = pos[i].z - pos[j].z; float d2 = dx * dx + dz * dz; if (d2 < 0.64f && d2 > 1e-8f) { float d = Mathf.Sqrt(d2); float k = (0.8f - d) * 0.5f / d; push.x += dx * k; push.z += dz * k; } }
                    if (push.sqrMagnitude > 0) cc[i].Move(push * 0.2f);
                }
                Physics.SyncTransforms();
                times[s] = sw.Elapsed.TotalMilliseconds;
            }
            var warm = times.Skip(60).OrderBy(x => x).ToArray();
            return $"bench actors={actors} steps={steps} meanMs={warm.Average():F4} p50Ms={warm[warm.Length / 2]:F4} p95Ms={warm[(int)(warm.Length * 0.95)]:F4} maxMs={warm[^1]:F4}\n";
        }
    }
}
