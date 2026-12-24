# Unity 6.3 LTS — Breaking Changes

**Last verified:** 2026-02-13

This document tracks breaking API changes and behavioral differences between Unity 2022 LTS
(likely in model training) and Unity 6.3 LTS (current version). Organized by risk level.

## HIGH RISK — Will Break Existing Code

### Entities/DOTS API Complete Overhaul
**Versions:** Entities 1.0+ (Unity 6.0+)

```csharp
// ❌ OLD (pre-Unity 6, GameObjectEntity pattern)
public class HealthComponent : ComponentData {
    public float Value;
}

// ✅ NEW (Unity 6+, IComponentData)
public struct HealthComponent : IComponentData {
    public float Value;
}

// ❌ OLD: ComponentSystem
public class DamageSystem : ComponentSystem { }

// ✅ NEW: ISystem (unmanaged, Burst-compatible)
public partial struct DamageSystem : ISystem {
    public void OnCreate(ref SystemState state) { }
    public void OnUpdate(ref SystemState state) { }
}
```

**Migration:** Follow Unity's ECS migration guide. Major architectural changes required.

---

### Input System — Legacy Input Deprecated
**Versions:** Unity 6.0+

```csharp
// ❌ OLD: Input class (deprecated)
if (Input.GetKeyDown(KeyCode.Space)) { }

// ✅ NEW: Input System package
using UnityEngine.InputSystem;
if (Keyboard.current.spaceKey.wasPressedThisFrame) { }
```

**Migration:** Install Input System package, replace all `Input.*` calls with new API.

---

### URP/HDRP Renderer Feature API Changes
**Versions:** Unity 6.0+

```csharp
// ❌ OLD: ScriptableRenderPass.Execute signature
public override void Execute(ScriptableRenderContext context, ref RenderingData data)

// ✅ NEW: Uses RenderGraph API
public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
```

**Migration:** Update custom render passes to use RenderGraph API.

---

## MEDIUM RISK — Behavioral Changes

### Addressables — Asset Loading Returns
**Versions:** Unity 6.2+

Asset loading failures now throw exceptions by default instead of returning null.
Add proper exception handling or use `TryLoad` variants.

```csharp
// ❌ OLD: Silent null on failure
var handle = Addressables.LoadAssetAsync<Sprite>("key");
var sprite = handle.Result; // null if failed

// ✅ NEW: Throws on failure, use try/catch or TryLoad
try {
    var handle = Addressables.LoadAssetAsync<Sprite>("key");
    var sprite = await handle.Task;
} catch (Exception e) {
    Debug.LogError($"Failed to load: {e}");
}
```

---

### Physics — Default Solver Iterations Changed
**Versions:** Unity 6.0+

Default solver iterations increased for better stability.
Check `Physics.defaultSolverIterations` if you rely on old behavior.

---

## LOW RISK — Deprecations (Still Functional)

### UGUI (Legacy UI)
**Status:** Deprecated but supported
**Replacement:** UI Toolkit

UGUI still works but UI Toolkit is recommended for new projects.

---

### Legacy Particle System
**Status:** Removed (2018.3). É o sistema antigo de emissores (Ellipsoid Particle Emitter e afins), **não** o `ParticleSystem` (Shuriken), que continua suportado.
**Replacement:** `ParticleSystem` (CPU) ou Visual Effect Graph (GPU).
*(Corrigido em 2026-12-24 após revisão do unity-specialist no ADR-006; não reverificado na documentação do 6.7.)*

---

### Old Animation System
**Status:** Deprecated
**Replacement:** Animator Controller (Mecanim)

---

## Platform-Specific Breaking Changes

### WebGL
- **Unity 6.0+**: WebGPU is now the default (WebGL 2.0 fallback available)
- Update shaders for WebGPU compatibility

### Android
- **Unity 6.0+**: Minimum API level raised to 24 (Android 7.0)

### iOS
- **Unity 6.0+**: Minimum deployment target raised to iOS 13

---

## Migration Checklist

When upgrading from 2022 LTS to Unity 6.3 LTS:

- [ ] Audit all DOTS/ECS code (complete rewrite likely needed)
- [ ] Replace `Input` class with Input System package
- [ ] Update custom render passes to RenderGraph API
- [ ] Add exception handling to Addressables calls
- [ ] Test physics behavior (solver iterations changed)
- [ ] Consider migrating UGUI to UI Toolkit for new UI
- [ ] Update WebGL shaders for WebGPU
- [ ] Verify minimum platform versions (Android/iOS)

---

**Sources:**
- https://docs.unity3d.com/6000.0/Documentation/Manual/upgrade-guides.html
- https://docs.unity3d.com/Packages/com.unity.entities@1.3/manual/upgrade-guide.html

---

## 6.6 → 6.7 (Unity 6.7 LTS, added 2026-12-22)

**Last verified:** 2026-12-22 — from the 6.7 upgrade guide (https://docs.unity.com/en-us/engine/6000.7/manual/upgrade-guides/upgrade-guide-unity67). Only the first ~40k of its ~68k characters were read verbatim; items marked *(summary)* come from a summary of the rest. **6.3 → 6.6 breaking changes are NOT SOURCEABLE here** — they were not read; see the theme list in `VERSION.md` and check Unity's upgrade guides for 6.4, 6.5 and 6.6 before migrating older code.

### Compile errors in 6.7 (APIs removed)
- **Playables Delay removed.** `PlayableExtensions.SetDelay/GetDelay/IsDelayed`, `PlayableBehaviour.OnBehaviourDelay`, `FrameData.effectiveParentDelay` and `PlayState.Delayed` no longer compile. Use a `PlayableBehaviour` that handles the delay, inserted as the parent playable.
- **Audio:** APIs obsolete since before Unity 6 are now errors. `AudioClip.isReadyToPlay` → `AudioClip.loadState`; `AudioSettings.SetDSPBufferSize` → `GetConfiguration`/`Reset`; `AudioReverbFilter`/`AudioReverbZone.roomRolloffFactor` removed with no replacement.
- **Entities:** `PlaybackPolicy` and its `EntityCommandBuffer` constructors removed; managed-component APIs obsolete; `SubScene` → `SubSceneReference`; `PostLoadCommandBuffer` → `RequestSceneLoaded.ImportEntity`.
- **Netcode for Entities 7.0.0** is an independent package again: `World` → `NetcodeWorld`, namespace `NetCode` → `Netcode`.
- **Navigation:** `UnityEngine.Experimental.AI` obsolete; `NavMeshQuery` → `NavWorld` + `NavQueryBuffer` in `Unity.AI.Navigation.LowLevel`.
- **Hierarchy:** several `HierarchyExtensions` methods are errors (for example `GetEntityId` → `Hierarchy.GetEntityIdFromNode`, `HierarchyWindow.InitializingView` → `BindView`).
- **Android:** `TouchScreenKeyboard.Android.consumesOutsideTouches` and `closeKeyboardOnOutsideTap` are errors; several Android Java types and methods are no longer public. iOS minimum is 16.0. (Not relevant to a Windows PC target, listed for completeness.)
- **XR:** `PlayerSettings.Android.ARCoreEnabled` and `PlayerLoop.ARCoreUpdate` are errors.

### Behavior changes
- **Windows** now links the C runtime dynamically.
- **Diagnostic data** is set per build profile and is enabled by default for Unity Cloud-linked projects.
- *(summary)* **UI Toolkit:** theme style sheet selectors now override built-in styles regardless of specificity; a "Legacy theme priority" setting restores the old behavior.
- *(summary)* `ProjectSettings/PackageManager.policy` is created on first open.
- *(summary)* **Input System** is now a core package that matches the Editor version; projects coming from 6.6 or earlier should keep the 1.x package.

**Not stated at https://docs.unity.com/en-us/engine/6000.7/manual/upgrade-guides/upgrade-guide-unity67:** anything about Humanoid, Animation Jobs (`IAnimationJob`), `AnimationClipPlayable` or foot IK. The project's animation scripts (`tools/animation/`) compiled and ran on 6000.7.1f1 on 2026-12-22, which is evidence for those APIs, not a source.

**Sources:**
- https://docs.unity.com/en-us/engine/6000.7/manual/upgrade-guides/upgrade-guide-unity67
- https://docs.unity.com/en-us/engine/6000.7/manual/whats-new/unity67
