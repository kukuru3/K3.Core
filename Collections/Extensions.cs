using System.Collections.Generic;

namespace K3 {
    public static class CollectionExtensions {
        public static V GetOrCreate<K,V>(this Dictionary<K,V> dict, K key) where V: new() {
            if (!dict.TryGetValue(key, out var existing)) {
                existing = dict[key] = new V();
            }
            return existing;
        }
        public static V GetOrCreate<K,V>(this Dictionary<K,V> dict, K key, System.Func<V> ctor) {
            if (!dict.TryGetValue(key, out var existing)) {
                existing = dict[key] = ctor();
            }
            return existing;
        }

        public static void RemoveWhereValue<K,V>(this Dictionary<K,V> dict, System.Predicate<V> removalCondition, System.Action<V> doForeach = null) {
            var keysToRemove = new List<K>();
            foreach (var kvp in dict)
                if (removalCondition(kvp.Value))
                    keysToRemove.Add(kvp.Key);

            foreach (var key in keysToRemove) {
                if (doForeach != null) doForeach(dict[key]);
                dict.Remove(key);
            
            }
        }
    }
}