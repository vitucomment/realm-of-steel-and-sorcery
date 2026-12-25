using System;
using UnityEngine;
namespace Spike
{
    /// <summary>Estado estático para medir vazamento entre entradas no Play Mode sem domain reload (ADR-003 item 2).</summary>
    public static class LeakProbe
    {
        public static int EntryCount;          // nunca zerado: conta entradas (só cresce se o domínio NÃO recarregar)
        public static int UnresetCounter;      // controle: nunca zerado, incrementado no boot
        public static int SessionRegistrations;// zerado na SubsystemRegistration (critério de zerar)
        static event Action Subscribers;
        public static int SubscriberCount => Subscribers?.GetInvocationList().Length ?? 0;
        static void Noop() { }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() { EntryCount++; SessionRegistrations = 0; Subscribers = null; }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot() { SessionRegistrations++; UnresetCounter++; Subscribers += Noop; }
    }
}
