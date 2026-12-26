namespace Realm.Foundation.Abstractions
{
    /// <summary>Fila da thread principal usada no pré-passo ou no quadro sem passo.</summary>
    public interface IActorQueue
    {
        /// <summary>Aplica liberações antes de nascimentos. Ex.: registry.ApplyPending().</summary>
        void ApplyPending();
    }
}
