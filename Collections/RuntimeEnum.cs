using System.Collections.Generic;

namespace K3.Collections { 

    // requirements: 
    // - no enum members known at compile-time.
    // - can refer to members via integer
    // - implicit conversion of string to id
    // - 

    public interface IRuntimeID {
        public int GetIdentifier();
    }

    public class RuntimeIDRegistry<TStruct> where TStruct: struct {
        List<string> stridlist = new() { "" }; // so that zeroth item is always unused and actual enums start at id 1.
        Dictionary<string, int> _lookup = new();

        internal void Register(string identifier) {
            if (identifier.Blank()) throw new System.ArgumentException("Supplied blank identifier ");
            if (_lookup.ContainsKey(identifier)) throw new System.ArgumentException($"Key {identifier} already exists");
            var nextID = stridlist.Count;
            stridlist.Add(identifier);
            _lookup[identifier] = nextID;
        }

        public TStruct GetByNameID(string nameID) {
            _lookup.TryGetValue(nameID, out var t);
            throw new System.NotImplementedException();
        }

        public string GetNameID(TStruct strukt) {
            throw new System.NotImplementedException();
        }
    }

    public static class RuntimeIDs {
        static Dictionary<System.Type, object > _registryOfRegistries = new();
        static RuntimeIDRegistry<T> GetRegistry<T>() where T : struct {
            var typekey = typeof(T);
            if (!_registryOfRegistries.TryGetValue(typekey, out var registry)) {
                registry = _registryOfRegistries[typekey] = new RuntimeIDRegistry<T>();
            }
            return (RuntimeIDRegistry<T>)registry;
        }

        public delegate int GetID<T>(T input);

        static public void RegisterType<T>(GetID<T> identity) {

        }

        static public string GetName<T>(T obj) where T : struct => GetRegistry<T>().GetNameID(obj);
        static public T Get<T>(string nameid) where T : struct => GetRegistry<T>().GetByNameID(nameid);
        static public void Register<T>(string nameid) where T : struct { 
            GetRegistry<T>().Register(nameid);
        }
    }



    struct Modifier {
        public readonly int id;
        public Modifier(int id) {
            this.id = id;
        }

    }

    static class Test {
        public static void Foo() {
            Modifier foo = default;
            RuntimeIDs.GetName(foo);
            RuntimeIDs.Get<Modifier>("string");
            RuntimeIDs.Register<Modifier>("string");

        }
    }
}