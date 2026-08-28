using System;
using System.Collections;
using System.Collections.Generic;

namespace K3.Collections {
    public class LazilyOrderedList<T> : ICollection<T> {
        List<T> _list = new();
        bool needsReorder;

        Comparison<T> comparison;
        Func<T, int> prioritizer;

        public LazilyOrderedList(Comparison<T> comparer) {
            this.comparison = comparer;
        }

        public LazilyOrderedList(Func<T, int> prioritizer) {
            this.prioritizer = prioritizer;
            comparison = CompareViaPrioritizer;
        }

        int CompareViaPrioritizer(T a, T b) {
            return prioritizer(a) - prioritizer(b);
        }

        public T this[int index] {
            get => _list[index];
            set {
                _list[index] = value;
                needsReorder = true;
            }
        }

        public void Add(T item) { _list.Add(item); needsReorder = true; }
        public void Clear() { _list.Clear(); needsReorder = true; }
        public bool Contains(T item) => _list.Contains(item);
        public void CopyTo(T[] array, int arrayIndex) => _list.CopyTo(array, arrayIndex);
        public bool Remove(T item) { var result = _list.Remove(item); if (result) needsReorder = true; return result; }

        public int RemoveAll(Predicate<T> predicate) {
            var result = _list.RemoveAll(predicate);
            if (result > 0) needsReorder = true;
            return result;
        }

        public int Count => _list.Count;

        public bool IsReadOnly => false;

        public IEnumerator<T> GetEnumerator() { 
            if (needsReorder) {
                _list.Sort(comparison);
                needsReorder = false;
            }
            return _list.GetEnumerator();
        }
        IEnumerator IEnumerable.GetEnumerator() {
            if (needsReorder) {
                _list.Sort(comparison);
                needsReorder = false;
            }
            return _list.GetEnumerator();
        }
    }
}