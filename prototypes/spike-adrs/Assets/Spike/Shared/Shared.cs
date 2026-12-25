namespace Realm.Shared
{
    /// <summary>Espelho dos índices do TagManager (ADR-010).</summary>
    public static class PhysicsLayers { public const int Environment = 6, EnvironmentNoCamera = 7, ActorBody = 8, Interactable = 9, Hazard = 10; }
    /// <summary>Vetor próprio sem engine.</summary>
    public readonly struct Float3 { public readonly float X, Y, Z; public Float3(float x, float y, float z) { X = x; Y = y; Z = z; } public static Float3 operator +(Float3 a, Float3 b) => new Float3(a.X + b.X, a.Y + b.Y, a.Z + b.Z); }
    /// <summary>Id de ator.</summary>
    public readonly struct ActorId { public readonly int Slot, Generation; public ActorId(int s, int g) { Slot = s; Generation = g; } }
}
