using System.Collections.Generic;

namespace Realm.Core.Damage
{
    /// <summary>
    /// Ordem total do lote (GDD 15, AC 9; ADR-001): quadro, slot do atacante, slot do alvo, <c>golpe_id</c>. O slot 0 é o
    /// ambiente, então pacotes ambientais vêm antes no empate de quadro. Chave inteira igual é duplicata (story 015).
    /// </summary>
    public sealed class HitOrderComparer : IComparer<HitPacket>
    {
        /// <summary>Compara dois pacotes pela chave total.</summary>
        public int Compare(HitPacket a, HitPacket b)
        {
            int c = a.Frame.CompareTo(b.Frame);
            if (c != 0) return c;
            c = a.Attacker.Slot.CompareTo(b.Attacker.Slot);
            if (c != 0) return c;
            c = a.Target.Slot.CompareTo(b.Target.Slot);
            return c != 0 ? c : a.HitId.CompareTo(b.HitId);
        }
    }
}
