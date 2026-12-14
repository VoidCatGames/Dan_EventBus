using System;
using DGP.EventBus;
using UnityEditor;
using VoidCat.Lookout;

namespace DGP.EventBus.Lookout {

    /// <summary>Forwards every raise the EventBus reports on <see cref="EventBusDiagnostics.EventRaised"/> (the event's
    /// type only, just before its handlers run, on any bus) to Lookout, so raises pulse live in the Lookout graph and
    /// reach its Trace. No payload or call site: the event doesn't pass them. Lookout's probe does nothing unless Play is
    /// on and a Lookout window is open. See Documentation~/Lookout.md.</summary>
    [InitializeOnLoad]
    internal static class EventBusLookoutHook {

        static EventBusLookoutHook() {
            EventBusDiagnostics.EventRaised -= Forward;
            EventBusDiagnostics.EventRaised += Forward;
        }

        // "(object)null" picks the (Type, object) overload. A bare null binds to RecordRaise<Type>, and every raise
        // would be recorded as an event named "Type".
        private static void Forward(Type eventType) => LookoutProbe.RecordRaise(eventType, (object)null);
    }
}
