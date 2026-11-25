using UnityEngine;

namespace K3.Effects {
    [CreateAssetMenu(fileName ="audio.preset.asset", menuName = "K3 Gamepak/Audio propagation preset")]
    public class AudioPreset : Resource {
        #pragma warning disable 649
        /// <summary>
        /// An exponential number. 0 is inaudible, 1 is whisper, 10 is mother of all nuclear blasts.
        /// </summary>
        [SerializeField][Range(0f, 1f)] float strengthFactor; // 0 is inaudible, 1 is whisper, 10 is nuke
        [SerializeField] bool linearRolloff;
        [SerializeField][Range(0f, 1f)]float dopplerLevel = 1f;
        [Tooltip("0 to 0.5: fully 3D, spread widening. 0.5 to 1: blends from 3D to fully 2D (heard the same anywhere).")]
        [SerializeField][Range(0f, 1f)]float ambient = 1f;
        [SerializeField] UnityEngine.Audio.AudioMixerGroup mixerGroup;

        #pragma warning restore 649
        public virtual void Apply(AudioSource source) {

            // Up to 0.5 the sound is fully 3D (only its spread widens, below); from 0.5 to 1 it blends to fully 2D.
            source.spatialBlend = ambient < 0.5f ? 1f : 1f - (ambient - 0.5f) * 2f;
            source.rolloffMode = linearRolloff ? AudioRolloffMode.Linear : AudioRolloffMode.Logarithmic;
            var D = Mathf.Pow((float)System.Math.E, strengthFactor * 10f) * 0.1F - 0.1F;
            if (source.rolloffMode == AudioRolloffMode.Logarithmic) {
                source.minDistance = D;
                source.maxDistance = D * 30;
            } else {
                source.minDistance = D / 2;
                source.maxDistance = D * 5; // numbers completely arbitrary!
            }
            source.dopplerLevel = dopplerLevel;
            source.spread = Mathf.Sqrt(ambient) * 180f;
            source.outputAudioMixerGroup = mixerGroup;
        }
    }

}

#if UNITY_EDITOR
namespace K3.Editor {
    using K3.Effects;
    using UnityEditor;

    [CustomEditor(typeof(AudioPreset))]
    class AudioPresetInspector : Editor {
        AudioPreset Target => (AudioPreset)target;
        public override void OnInspectorGUI() {
            base.OnInspectorGUI();
            var str = serializedObject.FindProperty("strengthFactor").floatValue;
            var linear = serializedObject.FindProperty("linearRolloff").boolValue;
            var D = Mathf.Pow((float)System.Math.E, str * 10f) * 0.1F - 0.1F;
            if (linear) {
                var minDist = D / 2;
                var maxDist = D * 5;
                EditorGUILayout.HelpBox($"Linear roloff, volume strongest at {minDist:F}m and falls off until inaudible at {maxDist:F}m", MessageType.Info);
            }else {
                var minDist = D;
                var maxDist = D * 30;
                EditorGUILayout.HelpBox($"Log roloff, volume starts decaying at {minDist:F}m and falls off quickly after that", MessageType.Info);
            }
        }
    }
}
#endif