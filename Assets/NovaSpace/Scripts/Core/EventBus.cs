using System;
using System.Collections.Generic;

namespace NovaSpace.Core
{
    /// <summary>
    /// Simple allocation-light typed event bus for cross-module communication.
    /// </summary>
    public static class EventBus
    {
        private static readonly Dictionary<Type, List<Delegate>> Subscribers = new Dictionary<Type, List<Delegate>>();

        public static void Subscribe<T>(Action<T> handler) where T : struct
        {
            if (handler == null) return;
            var key = typeof(T);
            if (!Subscribers.TryGetValue(key, out var list))
            {
                list = new List<Delegate>(8);
                Subscribers[key] = list;
            }

            if (!list.Contains(handler))
            {
                list.Add(handler);
            }
        }

        public static void Unsubscribe<T>(Action<T> handler) where T : struct
        {
            if (handler == null) return;
            if (Subscribers.TryGetValue(typeof(T), out var list))
            {
                list.Remove(handler);
            }
        }

        public static void Publish<T>(T evt) where T : struct
        {
            if (!Subscribers.TryGetValue(typeof(T), out var list) || list.Count == 0)
            {
                return;
            }

            // Iterate over a shallow copy so handlers can safely subscribe/unsubscribe during dispatch.
            var snapshot = list.ToArray();
            for (int i = 0; i < snapshot.Length; i++)
            {
                if (snapshot[i] is Action<T> typed)
                {
                    typed.Invoke(evt);
                }
            }
        }

        public static void ClearAll()
        {
            Subscribers.Clear();
        }
    }
}
