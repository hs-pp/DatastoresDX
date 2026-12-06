#if UNITY_EDITOR
using Unity.Scripting.LifecycleManagement;
using UnityEditor;
using UnityEngine;

namespace DatastoresDX.Runtime.DataCollections
{
    /// <summary>
    /// Editor only settings to test SoftRef.GetAsync with slow loads.
    /// Kept in EditorPrefs so they stay on this machine. Edit them in the settings box of the DatastoresDX window.
    /// </summary>
    public static class SoftRefSimulation
    {
        private const string MIN_DELAY_KEY = "DatastoresDX.SoftRefSimulation.MinDelay";
        private const string MAX_DELAY_KEY = "DatastoresDX.SoftRefSimulation.MaxDelay";

        // Own random so the game's UnityEngine.Random sequence is untouched.
        [NoAutoStaticsCleanup]
        private static readonly System.Random s_random = new();

        public static float MinDelay
        {
            get => EditorPrefs.GetFloat(MIN_DELAY_KEY, 0f);
            set => EditorPrefs.SetFloat(MIN_DELAY_KEY, Mathf.Max(0f, value));
        }

        public static float MaxDelay
        {
            get => EditorPrefs.GetFloat(MAX_DELAY_KEY, 0f);
            set => EditorPrefs.SetFloat(MAX_DELAY_KEY, Mathf.Max(0f, value));
        }

        internal static float PickDelay()
        {
            float min = MinDelay;
            float max = Mathf.Max(min, MaxDelay);
            return min + (float)s_random.NextDouble() * (max - min);
        }
    }
}
#endif
