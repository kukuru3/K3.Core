using UnityEngine;
using System.IO;

namespace K3.Serialization {

    public static class SerializationUtility {
        public static void Write(this BinaryWriter bw, Vector3 vector) {
            bw.Write(vector.x);
            bw.Write(vector.y);
            bw.Write(vector.z);
        }

        public static Vector3 ReadVector3(this BinaryReader bw) {
            var x = bw.ReadSingle();
            var y = bw.ReadSingle();
            var z = bw.ReadSingle();
            return new Vector3(x,y,z);
        }

        public static void Write(this BinaryWriter bw, Quaternion q) {
            bw.Write(q.x);
            bw.Write(q.y);
            bw.Write(q.z);
            bw.Write(q.w);
        }

        public static Quaternion ReadQuaternion(this BinaryReader bw) {
            var x = bw.ReadSingle();
            var y = bw.ReadSingle();
            var z = bw.ReadSingle();
            var w = bw.ReadSingle();
            return new Quaternion(x,y,z,w);
        }
    }

}