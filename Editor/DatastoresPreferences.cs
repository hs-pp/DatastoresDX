using DatastoresDX.Runtime.DataCollections;
using UnityEditor;

namespace DatastoresDX.Editor
{
    internal static class DatastoresPreferences
    {
        [SettingsProvider]
        private static SettingsProvider Create()
        {
            return new SettingsProvider("Preferences/DatastoresDX", SettingsScope.User)
            {
                label = "DatastoresDX",
                guiHandler = _ =>
                {
                    EditorGUILayout.LabelField("Simulated SoftRef Loads", EditorStyles.boldLabel);
                    EditorGUILayout.HelpBox("Applies to SoftRef.GetAsync in play mode in the editor. Each load waits a random time between Min and Max Delay.", MessageType.None);

                    EditorGUI.BeginChangeCheck();
                    float minDelay = EditorGUILayout.FloatField("Min Delay (s)", SoftRefSimulation.MinDelay);
                    float maxDelay = EditorGUILayout.FloatField("Max Delay (s)", SoftRefSimulation.MaxDelay);
                    if (EditorGUI.EndChangeCheck())
                    {
                        SoftRefSimulation.MinDelay = minDelay;
                        SoftRefSimulation.MaxDelay = maxDelay;
                    }
                },
                keywords = new[] { "SoftRef", "Delay", "Async", "Load" },
            };
        }
    }
}
