using UnityEngine;

namespace K3 {
    static public class Strings {
        static public bool Blank(this string str) => string.IsNullOrWhiteSpace(str);
    }
}